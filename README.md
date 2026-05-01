Advanced Windows Forms Calculator 🧮
A fully functional desktop calculator built with C# and .NET Windows Forms. While it features a standard calculator UI, it utilizes an advanced backend capable of parsing and processing complete, complex mathematical expressions at once using stack-based evaluation algorithms.

Features
Expression Parsing (BODMAS/PEMDAS): Implements a custom Infix to Postfix converter to seamlessly handle the correct order of operations.

Complex Equations: Supports nested parenthesis and multi-step calculations in a single expression.

Comprehensive Operations: Supports standard arithmetic (+, -, *, /), along with modulus (%) and exponentiation (^).

Intuitive UI: Clean and responsive Graphical User Interface bridging complex backend logic with a smooth user experience.

State Management: Handles continuous input, clear entry (CE), total clears (C), and prevents operator stacking errors.

Tech Stack
Language: C#

Framework: .NET Windows Forms

Data Structures: Stack<char> (for operators), Stack<int> (for operands)

How to Run
Open the project in Visual Studio.

Ensure the .NET Framework or .NET Core/5+ SDK is installed.

Build the solution (Ctrl + Shift + B).

Run the application (F5).
