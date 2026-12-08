using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace DolgozatProject
{
    [TestFixture]
    
    internal class DolgozatTest
    {
        Dolgozat jegy;

        [SetUp]
       
        public void Setup()
        {
            jegy = new Dolgozat();
        }

        //PontFelvesz

        [Test]
        public void Sikeresfelvetel()
        {
            Assert.That(() => jegy.PontFelvesz(2), Throws.Nothing);
        }

        [Test]
        public void KisebbMintMinuszEgy()
        {
            Assert.That(() => jegy.PontFelvesz(-3), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void NagyobbMintSzaz()
        {
            Assert.That(() => jegy.PontFelvesz(103), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        //MindenkiMegirta

        [Test]
        public void VanAkiNemIrtaMeg()
        {
            jegy.PontFelvesz(10);
            jegy.PontFelvesz(-1);
            jegy.PontFelvesz(99);
            Assert.That(() => jegy.MindenkiMegirta(), Is.False);
        }

        [Test]
        public void MindenkiMegirta()
        {
            jegy.PontFelvesz(10);
            jegy.PontFelvesz(52);
            jegy.PontFelvesz(99);
            Assert.That(() => jegy.MindenkiMegirta(), Is.True);
        }

        [Test]

        public void NincsElemAListabanMegirtaE()
        {
            Assert.That(() => jegy.MindenkiMegirta(), Throws.TypeOf<InvalidOperationException>());
        }

        //Bukas

        [Test]

        public void VanBukas()
        {
            jegy.PontFelvesz(10);
            jegy.PontFelvesz(49);
            jegy.PontFelvesz(99);
            Assert.That(() => jegy.Bukas(), Is.EqualTo(2));
        }

        [Test]
        public void NincsBukas()
        {
            jegy.PontFelvesz(80);
            jegy.PontFelvesz(50);
            jegy.PontFelvesz(99);
            Assert.That(() => jegy.Bukas(), Is.EqualTo(0));
        }

        [Test]

        public void NincsElemAListabanBukas()
        {
            Assert.That(() => jegy.Bukas(), Throws.TypeOf<InvalidOperationException>());
        }

        // Elegseges

        [Test]

        public void VanElegsegesAlso()
        {
            jegy.PontFelvesz(30);
            jegy.PontFelvesz(50);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Elegseges, Is.EqualTo(1));
        }


        [Test]
        public void VanElegsegesFelso()
        {
            jegy.PontFelvesz(33);
            jegy.PontFelvesz(60);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Elegseges, Is.EqualTo(1));
        }

        [Test]

        public void NincsElegseges()
        {
            jegy.PontFelvesz(80);
            jegy.PontFelvesz(22);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Elegseges, Is.EqualTo(0));
        }

        [Test]
        public void NincsElemAListabanElegseges()
        {
            Assert.That(() => jegy.Elegseges, Throws.TypeOf<InvalidOperationException>());
        }

        // Kozepes

        [Test]

        public void VanKozepesAlso()
        {
            jegy.PontFelvesz(55);
            jegy.PontFelvesz(61);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Kozepes, Is.EqualTo(1));
        }

        [Test]
        public void VanKozepesFelso()
        {
            jegy.PontFelvesz(55);
            jegy.PontFelvesz(70);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Kozepes, Is.EqualTo(1));
        }

        [Test]

        public void NincsKozepes()
        {
            jegy.PontFelvesz(80);
            jegy.PontFelvesz(51);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Kozepes, Is.EqualTo(0));
        }

        [Test]
        public void NincsElemAListabanKozepes()
        {
            Assert.That(() => jegy.Kozepes, Throws.TypeOf<InvalidOperationException>());
        }

        // Jo

        [Test]

        public void VanJoAlso()
        {
            jegy.PontFelvesz(55);
            jegy.PontFelvesz(71);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Jo, Is.EqualTo(1));
        }

        [Test]
        public void VanJoFelso()
        {
            jegy.PontFelvesz(55);
            jegy.PontFelvesz(80);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Jo, Is.EqualTo(1));
        }

        [Test]

        public void NincsJo()
        {
            jegy.PontFelvesz(84);
            jegy.PontFelvesz(51);
            jegy.PontFelvesz(99);
            Assert.That(jegy.Jo, Is.EqualTo(0));
        }

        [Test]
        public void NincsElemAListabanJo()
        {
            Assert.That(() => jegy.Jo, Throws.TypeOf<InvalidOperationException>());
        }

        // Jeles

        [Test]

        public void VanJelesAlso()
        {
            jegy.PontFelvesz(80);
            jegy.PontFelvesz(81);
            jegy.PontFelvesz(30);
            Assert.That(jegy.Jeles, Is.EqualTo(1));
        }

        [Test]

        public void NincsJeles()
        {
            jegy.PontFelvesz(30);
            jegy.PontFelvesz(51);
            jegy.PontFelvesz(70);
            Assert.That(jegy.Jeles, Is.EqualTo(0));
        }

        [Test]
        public void NincsElemAListabanJeles()
        {
            Assert.That(() => jegy.Jeles, Throws.TypeOf<InvalidOperationException>());
        }

        // Gyanus

       [Test]

       public void VanGyanus()
        {
            jegy.PontFelvesz(81);
            jegy.PontFelvesz(82);
            jegy.PontFelvesz(83);
            Assert.That(()=> jegy.Gyanus(4), Is.True);
        }

        [Test]
        public void NincsGyanus()
        {
            jegy.PontFelvesz(81);
            jegy.PontFelvesz(82);
            jegy.PontFelvesz(83);
            jegy.PontFelvesz(84);
            Assert.That(() => jegy.Gyanus(4), Is.False);
        }

        [Test]

        public void NegativKivalo()
        {
            Assert.That(() => jegy.Gyanus(-1), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        //Ervenytelen

        [Test]

        public void Ervenytelen()
        {
            jegy.PontFelvesz(-1);
            jegy.PontFelvesz(-1);
            jegy.PontFelvesz(83);
            jegy.PontFelvesz(84);
            Assert.That(jegy.Ervenytelen, Is.True);
        }

        [Test]
        public void NemErvenytelen()
        {
            jegy.PontFelvesz(-1);
            jegy.PontFelvesz(1);
            jegy.PontFelvesz(83);
            jegy.PontFelvesz(84);
            Assert.That(jegy.Ervenytelen, Is.False);
        }

        [Test]
        public void NincsElemAListabanErvenytelen()
        {
            Assert.That(() => jegy.Ervenytelen, Throws.TypeOf<InvalidOperationException>());
        }
    }
}
