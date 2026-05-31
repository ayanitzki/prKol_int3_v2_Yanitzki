using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_v2_Yanitzki
{
    public class ComplexNums
    {
        static public ArrayList ComplexNumsList = new ArrayList();
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNums(double re, double im)
        {
            Real = re;
            Imaginary = im;
        }

        public ComplexNums Plus(ComplexNums other)
        {
            return new ComplexNums(this.Real + other.Real, this.Imaginary + other.Imaginary);
        }
        public ComplexNums Minus(ComplexNums other)
        {
            return new ComplexNums(this.Real - other.Real, this.Imaginary - other.Imaginary);
        }
        public ComplexNums Multiply(ComplexNums other)
        {
            double real = this.Real * other.Real - this.Imaginary * other.Imaginary;
            double imag = this.Real * other.Imaginary + this.Imaginary * other.Real;
            return new ComplexNums(real, imag);
        }

        public override string ToString()
        {
            if (Imaginary >= 0)
            {
                return $"{Real} + {Imaginary}i";
            }
            else
            {
                return $"{Real} ({Imaginary})i";
            }
        }
    }
}
