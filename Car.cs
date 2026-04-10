using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_Dodge_Tuff
{
    class Car
    {

        private string model;// is the field for Model 

        public string Model { get { return model; } set { model = value; } } //is the property for Model

        public string Make { get; set; }//Uses automatic properties for the Make 

    }
}
