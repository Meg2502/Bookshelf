using System;
using System.Collections.Generic;
using System.Text;

namespace BookshelfBL.Models
{
    public class SubjectModel
    {
        public int? Id { get; private set; }
        public string Name { get; private set; }

        public SubjectModel(int? id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
