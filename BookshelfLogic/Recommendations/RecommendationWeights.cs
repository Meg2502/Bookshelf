using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Recommendations
{
    internal static class RecommendationWeights
    {
        internal static double CalculateWeight(double rating)
        {
            if (rating < 3)
            {
                double weight = (rating - 3) * 0.20;
                return weight;
            }
            if (rating >= 3 && rating < 3.5)
            {
                double weight = (rating - 3) * 0.60;
                return weight;
            }
            if (rating >= 3.5 && rating < 4)
            {
                double weight = 0.30 + (rating - 3.5) * 1.40;
                return weight;
            }
            if (rating >= 4 && rating < 5)
            {
                double weight = 1.00 + (rating - 4) * 0.50;
                return weight;
            }
            else if (rating == 5)
            {
                double weight = 1.50;
                return weight;
            }
            return 0; //anders not all code paths return value ?
        }
    }
}
