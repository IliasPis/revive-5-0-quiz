using System.Collections.Generic;

namespace PolyglotQuiz.Content
{
    /// <summary>A few questions of general knowledge in English, Greek and French, for the tests and the demo.</summary>
    public static class SampleQuestions
    {
        public static IReadOnlyList<Question> All { get; } = new[]
        {
            new Question("sunlight", topic: "Astronomy", rightChoice: 1)
                .In("en", "How long does sunlight take to reach the Earth?",
                    "The light travels about 150 million kilometres.",
                    "About eight seconds", "About eight minutes", "About eight hours")
                .In("el", "Πόση ώρα χρειάζεται το φως του Ήλιου για να φτάσει στη Γη;",
                    "Το φως διανύει περίπου 150 εκατομμύρια χιλιόμετρα.",
                    "Περίπου οκτώ δευτερόλεπτα", "Περίπου οκτώ λεπτά", "Περίπου οκτώ ώρες")
                .In("fr", "Combien de temps la lumière du Soleil met-elle pour atteindre la Terre ?",
                    "La lumière parcourt environ 150 millions de kilomètres.",
                    "Environ huit secondes", "Environ huit minutes", "Environ huit heures"),

            new Question("river", topic: "Geography", rightChoice: 2)
                .In("en", "Which river flows through Vienna, Budapest and Belgrade?",
                    "The Danube passes through four capitals.",
                    "The Rhine", "The Elbe", "The Danube")
                .In("el", "Ποιος ποταμός διασχίζει τη Βιέννη, τη Βουδαπέστη και το Βελιγράδι;",
                    "Ο Δούναβης περνά από τέσσερις πρωτεύουσες.",
                    "Ο Ρήνος", "Ο Έλβας", "Ο Δούναβης")
                .In("fr", "Quel fleuve traverse Vienne, Budapest et Belgrade ?",
                    "Le Danube traverse quatre capitales.",
                    "Le Rhin", "L’Elbe", "Le Danube"),

            new Question("water", topic: "Chemistry", rightChoice: 0)
                .In("en", "Which two elements form water?",
                    "Each molecule has two atoms of hydrogen and one of oxygen.",
                    "Hydrogen and oxygen", "Hydrogen and nitrogen", "Carbon and oxygen")
                .In("el", "Από ποια δύο στοιχεία αποτελείται το νερό;",
                    "Κάθε μόριο έχει δύο άτομα υδρογόνου και ένα οξυγόνου.",
                    "Από υδρογόνο και οξυγόνο", "Από υδρογόνο και άζωτο", "Από άνθρακα και οξυγόνο")
                .In("fr", "De quels deux éléments l’eau est-elle composée ?",
                    "Chaque molécule contient deux atomes d’hydrogène et un atome d’oxygène.",
                    "D’hydrogène et d’oxygène", "D’hydrogène et d’azote", "De carbone et d’oxygène"),

            new Question("planet", topic: "Astronomy", rightChoice: 0)
                .In("en", "Which planet is the largest in the Solar System?",
                    "Jupiter has more than twice the mass of all the other planets together.",
                    "Jupiter", "Saturn", "Neptune")
                .In("el", "Ποιος είναι ο μεγαλύτερος πλανήτης του Ηλιακού Συστήματος;",
                    "Ο Δίας έχει υπερδιπλάσια μάζα από όλους τους άλλους πλανήτες μαζί.",
                    "Ο Δίας", "Ο Κρόνος", "Ο Ποσειδώνας")
                .In("fr", "Quelle est la plus grande planète du Système solaire ?",
                    "Jupiter a plus de deux fois la masse de toutes les autres planètes réunies.",
                    "Jupiter", "Saturne", "Neptune"),

            new Question("island", topic: "Geography", rightChoice: 1)
                .In("en", "Which is the largest island in the Mediterranean?",
                    "Sicily has an area of more than 25,000 square kilometres.",
                    "Sardinia", "Sicily", "Cyprus")
                .In("el", "Ποιο είναι το μεγαλύτερο νησί της Μεσογείου;",
                    "Η Σικελία έχει έκταση πάνω από 25.000 τετραγωνικά χιλιόμετρα.",
                    "Η Σαρδηνία", "Η Σικελία", "Η Κύπρος")
                .In("fr", "Quelle est la plus grande île de la Méditerranée ?",
                    "La Sicile a une superficie de plus de 25 000 kilomètres carrés.",
                    "La Sardaigne", "La Sicile", "Chypre"),

            new Question("metal", topic: "Chemistry", rightChoice: 2)
                .In("en", "Which metal is liquid at room temperature?",
                    "Mercury melts at about −39 °C.",
                    "Lead", "Tin", "Mercury")
                .In("el", "Ποιο μέταλλο είναι υγρό σε θερμοκρασία δωματίου;",
                    "Ο υδράργυρος λιώνει περίπου στους −39 °C.",
                    "Ο μόλυβδος", "Ο κασσίτερος", "Ο υδράργυρος")
                .In("fr", "Quel métal est liquide à température ambiante ?",
                    "Le mercure fond à environ −39 °C.",
                    "Le plomb", "L’étain", "Le mercure"),
        };
    }
}
