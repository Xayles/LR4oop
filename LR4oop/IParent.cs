using System;

namespace LR4oop
{
    interface IParent
    {
        double Speed { get; }
        double CostPrice { get; }
        double Price { get; }
        void Method();
        string Info();
    }
}