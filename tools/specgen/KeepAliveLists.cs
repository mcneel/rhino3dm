// Drops a local list that only keeps managed objects alive for the GC (rhino 9.3,
// File3dmInstanceDefinitionTable.Add):
//
//     var keep_alive_attributes = new List<ObjectAttributes>();
//     ...   keep_alive_attributes.Add(att);
//     GC.KeepAlive(keep_alive_attributes);
//
// A local initialized with `new List<T>()` whose every use is a `.Add(x)` statement or the
// argument of GC.KeepAlive has no effect outside the .NET GC; the declaration and those
// statements are removed (each leaves an empty statement, so lines do not move). Applied to
// the portable parse, as LambdaHelpers.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

static class KeepAliveLists
{
    public static SyntaxNode Drop(SyntaxNode root)
    {
        var drop = new HashSet<StatementSyntax>();
        foreach (var ld in root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>())
        {
            if (ld.Declaration.Variables.Count != 1
                || ld.Declaration.Variables[0].Initializer?.Value is not ObjectCreationExpressionSyntax
                {
                    Type: GenericNameSyntax { Identifier.Text: "List" }, ArgumentList.Arguments.Count: 0
                })
                continue;
            var name = ld.Declaration.Variables[0].Identifier.Text;
            var scope = ld.Parent;
            var uses = scope.DescendantNodes().OfType<IdentifierNameSyntax>().Where(n => n.Identifier.Text == name).ToList();
            var stmts = new List<StatementSyntax>();
            foreach (var u in uses)
            {
                // `name.Add(x);`
                if (u.Parent is MemberAccessExpressionSyntax { Name.Identifier.Text: "Add" } ma && ma.Expression == u
                    && ma.Parent is InvocationExpressionSyntax { Parent: ExpressionStatementSyntax es1 })
                    stmts.Add(es1);
                // `GC.KeepAlive(name);`
                else if (u.Parent is ArgumentSyntax { Parent: ArgumentListSyntax { Arguments.Count: 1, Parent: InvocationExpressionSyntax
                         {
                             Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "KeepAlive" },
                             Parent: ExpressionStatementSyntax es2
                         } } })
                    stmts.Add(es2);
                else
                {
                    stmts = null;
                    break;
                }
            }
            if (stmts == null || stmts.Count == 0)
                continue;
            drop.Add(ld);
            drop.UnionWith(stmts);
        }
        if (drop.Count == 0)
            return root;
        return root.ReplaceNodes(drop, (o, _) => SyntaxFactory.EmptyStatement().WithTriviaFrom(o));
    }
}
