using System;

namespace Antlr4SyntaxBuilder
{
    public class NameBuilder
    {
        public virtual string RuleName(string ruleName)
        {
            return CamelCase(ruleName);
        }

        public virtual string TokenName(string tokenName)
        {
            return CamelCase(tokenName);
        }

        public virtual string LiteralName(string literal)
        {
            if (literal.Length == 3 && literal[0] == '\'' && literal[2] == '\'')
                literal = literal.Substring(1, 1);

            if (literal.Length > 1)
                throw new ArgumentOutOfRangeException(
                    $"Specified literal '{literal}' is too long. Expect a single character optionally in single quotes.");

            switch (literal)
            {
                case "*":
                    return "Asterisk";
                case "?":
                    return "Question";
                case "+":
                    return "Plus";
                case "-":
                    return "Hyphen";
                case "_":
                    return "Underscore";
                case "(":
                    return "ParenOpen";
                case ")":
                    return "ParenClose";
                case "<":
                    return "LessThan";
                case ">":
                    return "GreaterThan";
                case "{":
                    return "BraceOpen";
                case "}":
                    return "BraceClose";
                case "[":
                    return "BracketOpen";
                case "]":
                    return "BracketClose";
                case "~":
                    return "Tilde";
                case "`":
                    return "BackTick";
                case "!":
                    return "Exclamation";
                case "@":
                    return "AtSign";
                case "#":
                    return "Pound";
                case "$":
                    return "DollarSign";
                case "%":
                    return "Percent";
                case "^":
                    return "Caret";
                case "&":
                    return "Ampersand";
                case "=":
                    return "Equals";
                case "|":
                    return "Pipe";
                case "\\":
                    return "BackSlash";
                case "/":
                    return "Slash";
                case ",":
                    return "Comma";
                case ".":
                    return "Period";
                case ":":
                    return "Colon";
                case ";":
                    return "SemiColon";
                case "\"":
                    return "DoubleQuote";
                case "'":
                    return "SingleQuote";

                default:
                    var c = literal[0];
                    if (Char.IsLetter(c))
                        return literal;

                    var val = (int)c;
                    return $"Char{val}";
            }
        }

        protected virtual string CamelCase(string name)
        {
            var chars = new char[name.Length];
            bool capitalize = true;

            int t = 0;
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == '_')
                    capitalize = true;
                else if (i > 0) // not the first time
                    t++;

                if (capitalize)
                {
                    chars[t] = Char.ToUpperInvariant(name[i]);
                    capitalize = false;
                }
                else
                {
                    chars[t] = Char.ToLowerInvariant(name[i]);
                }
            }

            return new String(chars);
        }
    }
}