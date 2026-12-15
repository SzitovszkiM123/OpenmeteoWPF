using System;
using System.Collections.Generic;
using System.Text;

namespace OpenmeteoWPF.Model
{
    public class Idokod
    {
        public IdokodAdatok hourly { get; set; }
    }

    public class IdokodAdatok
    {
        public List<string> time { get; set; }
        public List<int?> weather_code { get; set; }
    }

    public static class IdokodLeiro
    {
        public static string Leir(int? kod)
        {
            return kod switch
            {
                0 => "Derült égbolt",
                1 => "Többnyire derült",
                2 => "Részben felhős",
                3 => "Borult",
                45 or 48 => "Köd",
                51 or 53 or 55 => "Szitálás",
                56 or 57 => "Ónos szitálás",
                61 => "Enyhe eső",
                63 => "Eső",
                65 => "Heves eső",
                66 or 67 => "Ónos eső",
                71 => "Enyhe havazás",
                73 => "Havazás",
                75 => "Erős havazás",
                77 => "Havaseső szemek",
                80 or 81 or 82 => "Zápor",
                85 or 86 => "Hózápor",
                95 => "Zivatar",
                96 or 99 => "Zivatar jégesővel",
                null => "Nincs adat"
            };
        }
    }
}
