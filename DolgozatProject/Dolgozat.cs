namespace DolgozatProject
{
    public class Dolgozat
    {
        public Dolgozat()
        {
            Jegyek = new List<int>();
        }

        internal List<int> Jegyek;




        public void PontFelvesz(int jegy)
        {
            if (jegy < -1 || jegy > 100)
            {
                throw new ArgumentOutOfRangeException("Nem megfelelő pontszámot adott meg!");
            }
            else
            {
                Jegyek.Add(jegy);
            }
        }

        public bool MindenkiMegirta()
        {
            if (Jegyek.Count != 0)
            {
                foreach (var item in Jegyek)
                {
                    if (item == -1)
                    {
                        return false;
                    }
                }
                return true;
            }
            else
            {
                throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
            }
        }

        public int Bukas()
        {

            int counter = 0;

            if (Jegyek.Count != 0)
            {
                foreach (var item in Jegyek)
                {
                    if (item != -1 && item < 50)
                    {
                        counter++;
                    }
                }
                return counter;
            }
            else
            {
                throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
            }
        }


        public int Elegseges
        {
            get
            {
                int counter = 0;

                if (Jegyek.Count != 0)
                {
                    foreach (var item in Jegyek)
                    {
                        if (item >= 50 && item <= 60)
                        {
                            counter++;
                        }
                    }
                    return counter;
                }
                else
                {
                    throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
                }
            }
        }

        public int Kozepes
        {
            get
            {
                int counter = 0;

                if (Jegyek.Count != 0)
                {
                    foreach (var item in Jegyek)
                    {
                        if (item >= 61 && item <= 70)
                        {
                            counter++;
                        }
                    }
                    return counter;
                }
                else
                {
                    throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
                }
            }
        }

        public int Jo
        {
            get
            {
                int counter = 0;

                if (Jegyek.Count != 0)
                {
                    foreach (var item in Jegyek)
                    {
                        if (item >= 71 && item <= 80)
                        {
                            counter++;
                        }
                    }
                    return counter;
                }
                else
                {
                    throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
                }
            }

        }

        public int Jeles
        {
            get
            {
                int counter = 0;

                if (Jegyek.Count != 0)
                {
                    foreach (var item in Jegyek)
                    {
                        if (item >= 81)
                        {
                            counter++;
                        }
                    }
                    return counter;
                }
                else
                {
                    throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
                }
            }

        }

        public bool Gyanus(int kivalok)
        {
            if (kivalok >= 0)
            {
                if (Jeles > kivalok)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Nem lehet negatív kiváló!");
            }
        }

        public bool Ervenytelen
        {
            get
            {
                int counter = 0;
                if (Jegyek.Count != 0)
                {
                    foreach (var item in Jegyek)
                    {
                        if (item == -1)
                        {
                            counter++;
                        }
                    }
                    if (counter >= Jegyek.Count)
                    {
                        return true;
                    }
                    return false;
                }
                else
                {
                    throw new InvalidOperationException("A lista nem tartalmaz egy pontszámot sem.");
                }
            }
        }
    }
}
