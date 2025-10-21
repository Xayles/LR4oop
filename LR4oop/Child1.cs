using System;

namespace LR4oop
{
    class Child1 : IParent, IComparable<IParent>
    {
        private double speed;
        private double costPrice;
        private double price;

        public double Speed => speed;
        public double CostPrice => costPrice;
        public double Price => price;

        public Child1(double speed, double costPrice)
        {
            this.speed = speed;
            this.costPrice = costPrice;
            this.price = 0;
        }

        public void Method()
        {
            if (speed == 0) price = double.PositiveInfinity;
            else price = costPrice / speed;
        }

        public string Info()
        {
            return $"[МОРСЬКИЙ] Speed={speed:F2}, CostPrice={costPrice:F2}, Price={price:F2}";
        }

        public int CompareTo(IParent other)
        {
            if (other == null) return 1;
            return this.Speed.CompareTo(other.Speed);
        }
    }
}