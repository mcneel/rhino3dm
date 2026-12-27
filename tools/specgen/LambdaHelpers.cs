// Inlines calls to a private helper that, in the portable build, only invokes its delegate
// parameter on one expression (rhino 9.3, RH-99970: PostEffectData.Change):
//
//     bool Change(Func<IntPtr, bool> change)
//     {
//     #if RHINO_SDK
//       ... (the document path)
//     #endif
//       var ret = change(CppPointer);
//       GC.KeepAlive(this);
//       return ret;
//     }
//
// so `return Change(p => F(p, x));` reads as `return F(CppPointer, x);` and the statement
// `Change(p => { G(p, value); return true; });` as `{ G(CppPointer, value); }` -- the native calls
// the extractor and translator look for. Applied to the portable parse only (the RHINO_SDK view
// keeps the helper's document path). Replacements keep the original trivia, so lines do not move.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

static class LambdaHelpers
{
    public static SyntaxNode Inline(SyntaxNode root)
    {
        var helpers = new Dictionary<(string, string), ExpressionSyntax>();
        foreach (var md in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
        {
            if (md.Body == null || md.ParameterList.Parameters.Count != 1
                || !md.Modifiers.Any(SyntaxKind.PrivateKeyword) && md.Modifiers.Any(m => m.Kind() is SyntaxKind.PublicKeyword
                    or SyntaxKind.InternalKeyword or SyntaxKind.ProtectedKeyword))
                continue;
            var prm = md.ParameterList.Parameters[0];
            if (prm.Type is not GenericNameSyntax { Identifier.Text: "Func" })
                continue;
            var f = prm.Identifier.Text;
            var sts = md.Body.Statements.Where(s => !IsKeepAlive(s)).ToList();
            ExpressionSyntax arg = null;
            if (sts.Count == 1 && sts[0] is ReturnStatementSyntax r1)
                arg = DelegateArg(r1.Expression, f);
            else if (sts.Count == 2 && sts[0] is LocalDeclarationStatementSyntax { Declaration.Variables: { Count: 1 } vs }
                     && vs[0].Initializer?.Value is { } init
                     && sts[1] is ReturnStatementSyntax { Expression: IdentifierNameSyntax rid }
                     && rid.Identifier.Text == vs[0].Identifier.Text)
                arg = DelegateArg(init, f);
            var type = md.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.Text;
            if (arg != null && type != null)
                helpers[(type, md.Identifier.Text)] = arg;
        }
        return helpers.Count == 0 ? root : new Rewriter(helpers).Visit(root);
    }

    static bool IsKeepAlive(StatementSyntax s) =>
        s is ExpressionStatementSyntax { Expression: InvocationExpressionSyntax
        {
            Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "KeepAlive" }
        } };

    // `f(E)` -> E
    static ExpressionSyntax DelegateArg(ExpressionSyntax e, string f) =>
        e is InvocationExpressionSyntax { Expression: IdentifierNameSyntax id, ArgumentList.Arguments: { Count: 1 } a }
        && id.Identifier.Text == f ? a[0].Expression : null;

    sealed class Rewriter : CSharpSyntaxRewriter
    {
        readonly Dictionary<(string, string), ExpressionSyntax> _helpers;
        public Rewriter(Dictionary<(string, string), ExpressionSyntax> helpers) { _helpers = helpers; }

        // the helper call's lambda, when `inv` is one: (parameter name, lambda, argument the helper passes)
        (string, LambdaExpressionSyntax, ExpressionSyntax)? Match(InvocationExpressionSyntax inv)
        {
            if (inv.Expression is not IdentifierNameSyntax id || inv.ArgumentList.Arguments.Count != 1)
                return null;
            var type = inv.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.Text;
            if (type == null || !_helpers.TryGetValue((type, id.Identifier.Text), out var arg))
                return null;
            return inv.ArgumentList.Arguments[0].Expression switch
            {
                SimpleLambdaExpressionSyntax s => (s.Parameter.Identifier.Text, s, arg),
                ParenthesizedLambdaExpressionSyntax { ParameterList.Parameters: { Count: 1 } ps } p => (ps[0].Identifier.Text, p, arg),
                _ => null,
            };
        }

        public override SyntaxNode VisitExpressionStatement(ExpressionStatementSyntax node)
        {
            // `Helper(p => { S...; return <literal>; });`: the result is discarded, so the statements run
            if (node.Expression is InvocationExpressionSyntax inv && Match(inv) is var (pn, lam, arg)
                && lam.Block is { } blk && blk.Statements.Count > 0
                && blk.Statements.Last() is ReturnStatementSyntax { Expression: LiteralExpressionSyntax })
            {
                var body = blk.WithStatements(SyntaxFactory.List(blk.Statements.Take(blk.Statements.Count - 1)));
                return ((BlockSyntax)new Substitute(pn, arg).Visit(body)).WithTriviaFrom(node);
            }
            return base.VisitExpressionStatement(node);
        }

        public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax node)
        {
            // `Helper(p => E)` -> E[p := the helper's argument]
            if (Match(node) is var (pn, lam, arg) && lam.ExpressionBody is { } e)
                return SyntaxFactory.ParenthesizedExpression((ExpressionSyntax)new Substitute(pn, arg).Visit(e))
                    .WithTriviaFrom(node);
            return base.VisitInvocationExpression(node);
        }
    }

    sealed class Substitute : CSharpSyntaxRewriter
    {
        readonly string _name;
        readonly ExpressionSyntax _with;
        public Substitute(string name, ExpressionSyntax with) { _name = name; _with = with; }
        public override SyntaxNode VisitIdentifierName(IdentifierNameSyntax n) =>
            n.Identifier.Text == _name && !(n.Parent is MemberAccessExpressionSyntax pm && pm.Name == n)
                ? _with.WithTriviaFrom(n) : n;
    }
}
