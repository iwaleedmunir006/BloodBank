using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank
{
    public class Admin : User
    {
        public Bank Bank { get; set; }
    }
}

/*
 Association
    - Inheritence
    - Composition -> Life of Composed object/class depends on Parent
    - Week association
 */