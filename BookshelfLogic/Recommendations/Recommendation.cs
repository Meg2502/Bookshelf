using BookshelfBL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Recommendations
{
    public class Recommendation
    {
        public decimal Score { get; private set; }
        public BookModel Book { get; private set; }
        public bool IsSequel { get; private set; }
    }
}
