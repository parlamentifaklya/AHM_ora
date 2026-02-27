namespace AHM
{
    public class AHM
    {
        public class ReferenceToNullPartException : Exception
        {
            public ReferenceToNullPartException(string message) : base(message) { }
        }

        public class DifferentSizeException : Exception
        {
            public DifferentSizeException(string message) : base(message) { }
        }

        private List<double> x = new();
        private int dim;

        public AHM(int m)
        {
            dim = m;
            for (int i = 0; i < dim*(dim+1)/2; i++)
            {
                x.Add(0);
            }
        }

        private int Ind(int i, int j) => j - 1 + (i * (i - 1) / 2);

        public double this[int i, int j]
        {
            get
            {
                int ind = Ind(i, j);
                if (i <= 0 || i > dim || j <= 0 || j > dim)
                {
                    throw new IndexOutOfRangeException();
                }
                if (i >= j)
                {
                    return x[Ind(i, j)];
                }
                else
                {
                    return 0;
                }
            }
            set
            {
                if (i <= 0 || i > dim || j <= 0 || j > dim)
                {
                    throw new IndexOutOfRangeException();
                }
                if (i >= j)
                {
                    x[Ind(i, j)] = value;
                } 
                else
                {
                    throw new ReferenceToNullPartException("Cannot set an element above the main diagonal");
                }
            }
        }

        public static AHM operator +(AHM a, AHM b)
        {
            if (a.dim != b.dim)
            {
                throw new DifferentSizeException("The two matrices have different dimensions");
            }
            AHM result = new(a.dim);
            for (int i = 1; i <= a.dim; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    result[i, j] = a[i, j] + b[i, j];
                }
            }
            return result;
        }

        public static AHM operator *(AHM a, AHM b)
        {
            if (a.dim != b.dim)
            {
                throw new DifferentSizeException("The two matrices have different dimensions");
            }
            AHM result = new(a.dim);
            for (int i = 1; i <= a.dim; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    double sum = 0;
                    for (int k = 1; k <= a.dim; k++)
                    {
                        sum += a[i, k] * b[k, j];
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }

        public override string ToString()
        {
            string s = "";
            for (int i = 1; i <= dim; i++)
            {
                for (int j = 1; j <= dim; j++)
                {
                    s += $"{this[i, j],8:F2} ";
                }
                s += "\n";
            }
            return s;
        }
    }
}