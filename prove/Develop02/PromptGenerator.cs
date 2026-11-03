using System;
using System.Collections.Generic;

class PromptGenerator
{
    public List<string> _prompts = new List<string>
    {
        "What small victory did I have today?",
        "Who helped me today, and how?",
        "What surprised me today?",
        "What did I learn about myself today?",
        "What ordinary moment am I grateful for today?",
        "What is one thing I want to try tomorrow?"
    };

    public string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Count);
        return _prompts[index];
    }
}
