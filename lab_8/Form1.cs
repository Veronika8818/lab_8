using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab_8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        public interface ICat
        {
            string GetInfo();
        }

 

        public class HomeCat : ICat
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Description { get; set; }

            public HomeCat(string name, int age, string description)
            {
                Name = name;
                Age = age;
                Description = description;
            }

            public string GetInfo()
            {
                return $"Домашній кіт {Name}, {Age} років. {Description}";
            }
        }

        public class StreetCat : ICat
        {
            public string Name { get; set; }
            public string Description { get; set; }

            public StreetCat(string name, string description)
            {
                Name = name;
                Description = description;
            }

            public string GetInfo()
            {
                return $"Вуличний кіт {Name}. {Description}";
            }
        }

        public class PurebredCat : ICat
        {
            public string Name { get; set; }
            public string Breed { get; set; }
            public string Description { get; set; }

            public PurebredCat(string name, string breed, string description)
            {
                Name = name;
                Breed = breed;
                Description = description;
            }

            public string GetInfo()
            {
                return $"Породистий кіт {Name}. Порода: {Breed}. {Description}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var output = new StringBuilder();

         
            List<ICat> cats = new List<ICat>
            {
                new HomeCat("Мурчик", 3, "Любить спати."),
                new HomeCat("Іпатій", 6, "Проводить котячі церковні збори."),
                new StreetCat("Рижик", "Наглий."),
                new PurebredCat("Наполеон", "Манчкін", "Постійно розширює територію власного туалету."),
                new HomeCat("Тетрагідроканабінол", 4, "Коментарі тут зайві."),
                new HomeCat("Фляга", 5, "Любить випивати."),
                new HomeCat("Вася", 4, "Ловелас.")
            };

           
            output.AppendLine("Інформація про котиків:\n");

            foreach (var cat in cats)
            {
                output.AppendLine(cat.GetInfo());
            }

          
            output.AppendLine("\nКотики з парним віком:\n");

            var evenAgeCats = cats
                .OfType<HomeCat>()          
                .Where(c => c.Age % 2 == 0); 

            foreach (var c in evenAgeCats)
            {
                output.AppendLine($"{c.Name} – {c.Age} років");
            }

            label1.Text = output.ToString();
        }
    }
}
