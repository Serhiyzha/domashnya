using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace domashnya
{
    public class MyMatrix
    {
        private int[,] matrix;

        public MyMatrix(int[,] matric)
        {
            matrix = matric;
        }

        public double this[int Index]
        {
            get
            {
                double sum = 0;
                int stovpec = matrix.GetLength(1);
                for (int j = 0; j < stovpec; j++)
                {
                    sum = sum + matrix[Index, j];
                }

                return sum / stovpec;
            }
        }
        public long result
        {
            get
            {
                long product = 1;
                foreach (int number in matrix)
                {
                    product = product * number;
                }
                return product;
            }
        }
    }
}