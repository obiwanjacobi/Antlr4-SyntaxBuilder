# Antlr4 Syntax Builder

- Have a root object that receives the text. Any generator object can be constructed with this root object.
- Have a (runtime) mapping for literal token name translation. '?' => 'Quest', '*' => 'Astx' etc.
- Have plugable name builder for translating rule names to code names. 'my_rule' => 'MyRule'
- Have helpers for common g4 grammar constructs.
- Have whitespace functions on every node. Detect when whitespace is ignored in grammar?

## Naming

Grammar is recursive. Names will be recursive. To prevent super long class names we'll use nested classes.

Grammar:

```g4
rule1: rule2 | rule3;
rule2: (TOKEN1 | TOKEN2) Rule4*;
rule3: TOKEN3 | TOKEN4;
rule4: TOKEN5*;

TOKEN1: '+';
TOKEN2: '-';
TOKEN3: [a-f];
TOKEN4: [A-F];
TOKEN5: [0-9];
```

Usage:

```C#
TextWriter writer = ...;
writer.Rule1()              // extension method
    .Rule2()                // or Rule3()
    .Token1                 // or Token2 (token=property)
    .Rule4("123")           // validated against TOKEN5
    .Rule4("456", "789")    // multiple Rule4's and multiple TOKEN5's

var s = writer.ToString();  // generated code as text
```

Parser Rules:
- parser rule spec => class
- single tokens is output implicitly
`rule1: TOKEN1 rule2 TOKEN2` TOKEN1 and TOKEN2 are output when rule2 is 'called'.
- mulitple token choices (or) become poperties
- multiple literal token seq are concatenated into a single property
- multiple value token seq are each a level property
- single token parser rules become method parameters?
- multiple rule choices (or) become methods
- Properties and Methods return the rule class - or void when there are no more rules/tokens.
- ZeroOrMore, OneOrMore and ZeroOrOne Cardinality props/methods return own rule class?

Token Rules:
- Token value validation.

## TODO

- Support import on grammar files. With correct overrides.
