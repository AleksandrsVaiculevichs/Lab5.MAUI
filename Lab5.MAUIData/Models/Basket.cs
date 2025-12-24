using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.MAUIData.Models
{
    public class Basket
    {
        public int Id { get; set; }
        public int BasketNumber { get; set; }
        public string BasketType { get; set; }
        public int BasketSize { get; set; }
    }
}
