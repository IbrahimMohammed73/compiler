using System;
using System.Collections.Generic;

namespace compiler_project   
{
    class Parser
    {
        List<Form1.Token> tokens;
        int index = 0;

        public Parser(List<Form1.Token> tokens)
        {
            this.tokens = tokens;
        }

        Form1.Token Current()
        {
            if (index < tokens.Count)
                return tokens[index];
            return null;
        }

        void Match(string type)
        {
            if (Current() != null && Current().Type == type)
                index++;
            else
                throw new Exception("Syntax Error عند: " + Current()?.Lexeme);
        }

        public void Parse()
        {
            Statement();
        }

        void Statement()
        {
            if (Current().Type == "Identifier")
                Assignment();

            else if (Current().Lexeme == "check")
                Check();

            else if (Current().Lexeme == "repeat")
                Repeat();

            else
                throw new Exception("Invalid Statement");
        }
        void Check()
        {
            Match("Keyword"); 

            Condition();

            if (Current().Lexeme == "then")
                index++;
            else
                throw new Exception("Missing then");

            Statement();
        }
        void Condition()
        {
            Expression();

            if (Current() != null &&
               (Current().Lexeme == "<" || Current().Lexeme == ">" || Current().Lexeme == "=="))
            {
                index++;
            }
            else
                throw new Exception("Invalid Condition");

            Expression();
        }
        void Repeat()
        {
            Match("Keyword"); 

            Statement(); 

            if (Current().Lexeme == "until")
                index++;
            else
                throw new Exception("Missing until");

            Condition();
        }

        void Assignment()
        {
            Match("Identifier");
            Match("Assignment_Op");
            Expression();
        }
        void Expression()
        {
            Term();

            while (Current() != null &&
                  (Current().Lexeme == "+" || Current().Lexeme == "-"))
            {
                index++;
                Term();
            }
        }

        void Term()
        {
            Factor();

            while (Current() != null &&
                  (Current().Lexeme == "*" || Current().Lexeme == "/"))
            {
                index++;
                Factor();
            }
        }

        void Factor()
        {
            if (Current().Type == "Identifier")
                Match("Identifier");

            else if (Current().Type == "Number")
                Match("Number");

            else if (Current().Lexeme == "(")
            {
                Match("Left_Paren");
                Expression();
                Match("Right_Paren");
            }
            else
                throw new Exception("Invalid Expression");
        }
    }
}