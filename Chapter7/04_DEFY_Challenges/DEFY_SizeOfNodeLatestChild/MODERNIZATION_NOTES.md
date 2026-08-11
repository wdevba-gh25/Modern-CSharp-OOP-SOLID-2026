# Modernization notes

The 2013 code depended on UI-oriented tree-node ideas and included abandoned recursive LINQ experiments. The project name was ambiguous about what “size” and “latest child” meant.

The 2026 version assumes the intended result is the deepest leaf; when multiple leaves share that depth, the leaf encountered latest during left-to-right depth-first traversal wins. A small domain node type replaces any Windows Forms dependency. This assumption is explicitly documented because the historical project did not define the rule completely.
