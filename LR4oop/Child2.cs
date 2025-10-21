using System;

namespace LR4oop
{
    class Child2 : IParent, IComparable<IParent>
    {
        private double speed;
        private double costPrice;
        private double roadFee;
        private double price;

        public double Speed => speed;
        public double CostPrice => costPrice;
        public double Price => price;
        public double RoadFee => roadFee;

        public Child2(double speed, double costPrice, double roadFee)
        {
            this.speed = speed;
            this.costPrice = costPrice;
            this.roadFee = roadFee;
            this.price = 0;
        }

        public void Method()
        {
            if (speed == 0) price = double.PositiveInfinity;
            else price = (costPrice / speed) + roadFee;
        }

        public string Info()
        {
            return $"[НАЗЕМНИЙ] Speed={speed:F2}, CostPrice={costPrice:F2}, RoadFee={roadFee:F2}, Price={price:F2}";
        }

        public int CompareTo(IParent other)
        {
            if (other == null) return 1;
            return this.Speed.CompareTo(other.Speed);
        }
    }
}