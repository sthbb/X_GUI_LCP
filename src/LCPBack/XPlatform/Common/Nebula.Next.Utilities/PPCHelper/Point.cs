namespace Nebula.Next.Utilities.PPCHelper
{
    public class Point
    {
        public virtual double X { get; set; }

        public virtual double Y { get; set; }

        public virtual double Z { get; set; }

        public void Clear()
        {
            X = 0;
            Y = 0;
            Z = 0;
        }
    }
}
