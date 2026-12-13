using System;

namespace BasicCSharpExtensions
{
    /// <summary>
    /// A class that extends the functionality of System.Random class with additional methods and utilities.
    /// </summary>
    public static class RandomExtensions
    {
        /// <summary>
        /// Generates a random double value between the specified minimum and maximum values.
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="minValue">The minimum value.</param>
        /// <param name="maxValue">The maximum value.</param>
        /// <returns>A random double value between the specified minimum and maximum values</returns>
        public static double NextDouble(this System.Random random, double minValue = 0, double maxValue = 1)
        {
            if (minValue >= maxValue)
            {
                throw new ArgumentException("minValue must be less than maxValue");
            }
            return (random.NextDouble() * (maxValue - minValue) + minValue);
        }

        /// <summary>
        /// Generates a random float value between the specified minimum and maximum values.
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="minValue">The minimum value.</param>
        /// <param name="maxValue">The maximum value.</param>
        /// <returns>A random float value between the specified minimum and maximum values</returns>
        public static float NextFloat(this System.Random random, float minValue = 0, float maxValue = 1)
        {
            if (minValue >= maxValue)
            {
                throw new ArgumentException("minValue must be less than maxValue");
            }
            return (float)NextDouble(random, minValue, maxValue);
        }

        /// <summary>
        /// Generates a random double value following a Gaussian (normal) distribution with the specified mean and standard deviation, clamped by minimum and maximum values. By default, it generates a standard normal distribution (mean = 0, stdDev = 1) with no clamping.
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="mean">The mean value.</param>
        /// <param name="stdDev">The standard deviation.</param>
        /// <param name="minValue">The minimum value.</param>
        /// <param name="maxValue">The maximum value.</param>
        /// <returns>A random double value following a Gaussian (normal) distribution.</returns>
        public static double NextGaussianDouble(this System.Random random, double mean = 0, double stdDev = 1, float minValue = float.NegativeInfinity, float maxValue = float.PositiveInfinity)
        {
            if (minValue >= maxValue)
            {
                throw new ArgumentException("minValue must be less than maxValue");
            }

            // Use Box-Muller transform to generate a normally distributed random number
            double u1 = 1.0 - random.NextDouble(); // Uniform(0,1] random doubles
            double u2 = 1.0 - random.NextDouble();
            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2); // Random normal(0,1)
            return Math.Clamp(mean + stdDev * randStdNormal, minValue, maxValue); // Random normal(mean,stdDev^2)

        }

        /// <summary>
        /// Generates a random float value following a Gaussian (normal) distribution with the specified mean and standard deviation, clamped by minimum and maximum values. By default, it generates a standard normal distribution (mean = 0, stdDev = 1) with no clamping.
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="mean">The mean value.</param>
        /// <param name="stdDev">The standard deviation.</param>
        /// <param name="minValue">The minimum value.</param>
        /// <param name="maxValue">The maximum value.</param>
        /// <returns>A random float value following a Gaussian (normal) distribution.</returns>
        public static float NextGaussianFloat(this System.Random random, float mean = 0, float stdDev = 1, float minValue = float.NegativeInfinity, float maxValue = float.PositiveInfinity)
        {
            return (float)NextGaussianDouble(random, mean, stdDev, minValue, maxValue);
        }

        /// <summary>
        /// Generates a random integer value following a binomial distribution with the specified number of trials (n) and probability of success (p).
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="n">The number of trials.</param>
        /// <param name="p">The probability of success.</param>
        /// <returns>A random integer value following a binomial distribution with the specified number of trials (n) and probability of success (p).</returns>
        public static int NextBinomial(this System.Random random, int n, double p)
        {
            if (n < 0)
            {
                throw new ArgumentException("n must be non-negative");
            }
            if (p < 0 || p > 1)
            {
                throw new ArgumentException("p must be in the range [0, 1]");
            }
            int x = 0;
            for (int i = 0; i < n; i++)
            {
                if (random.NextDouble() < p)
                {
                    x++;
                }
            }
            return x;
        }


        /// <summary>
        /// Generates a random boolean value with the specified probability of being true (pTrue). By default, it generates a boolean value with a 50% chance of being true.
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <param name="pTrue">The probability of returning true (by default 0.5).</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static bool NextBoolean(this System.Random random, double pTrue = 0.5)
        {
            if (pTrue < 0 || pTrue > 1)
            {
                throw new ArgumentException("pTrue must be in the range [0, 1]");
            }
            return random.NextDouble() < pTrue;
        }

        /// <summary>
        /// Generates a random point (x, y) uniformly distributed within the unit circle (radius = 1). The point is represented as a tuple of two double values (x, y).
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <returns>A point within the unit circle chosen uniformly at random.</returns>
        public static (double, double) NextPointInUnitCircle(this System.Random random)
        {
            double angle = random.NextDouble(0, 2 * Math.PI);
            double r = Math.Sqrt(random.NextDouble());
            double x = (double)(r * Math.Cos(angle));
            double y = (double)(r * Math.Sin(angle));
            return (x, y);
        }

        /// <summary>
        /// Generates a random point (x, y) uniformly distributed on the boundary of the unit circle (radius = 1). The point is represented as a tuple of two double values (x, y).
        /// </summary>
        /// <param name="random">The System.Random object.</param>
        /// <returns>A point on the boundary of the unit circle chosen uniformly at random.</returns>
        public static (double, double) NextPointOnUnitCircle(this System.Random random)
        {
            double angle = random.NextDouble(0, 2 * Math.PI);
            double x = (double)(Math.Cos(angle));
            double y = (double)(Math.Sin(angle));
            return (x, y);
        }
    }
}

