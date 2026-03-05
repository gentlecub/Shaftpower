using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShaftpowerTest
{
    static class Utility
    {
        public static string ChangeValueSpeedLog(int speed, string stw)
        {
            string[] stwArray = stw.Split(',');
            Random random = new Random();

            // Validación para asegurarse de que los arrays tienen los índices necesarios
            if (stwArray.Length <= 5)
            {
                throw new ArgumentException("Los valores de stw o sog no tienen el formato esperado.");
            }

            if (speed == 0)
            {
                stwArray[5] = "0.0";
            }
            else if (speed > 0 && speed < 10)
            {
                stwArray[5] = "0.0";
               
            }
            else if (speed >= 10 && speed < 15)
            {
                stwArray[5] = random.Next(1, 8).ToString("0.0", CultureInfo.InvariantCulture);
               
            }
            else if (speed >= 50 && speed < 121)
            {
                stwArray[5] = random.Next(8, 12).ToString("0.0", CultureInfo.InvariantCulture); // Corrige el rango
               
            }

            // Reconstruir los strings a partir de los arrays
            string updatedStw = string.Join(",", stwArray);
           

            return updatedStw;
        }
        public static string ChangeValueGps(int speed,string sog)
        {
           
            string[] sogArray = sog.Split(','); // Corrige el uso de sog en lugar de stw
            Random random = new Random();

            // Validación para asegurarse de que los arrays tienen los índices necesarios
            if (sogArray.Length <= 7)
            {
                throw new ArgumentException("Los valores de stw o sog no tienen el formato esperado.");
            }

            if (speed == 0)
            {
               
                sogArray[7] = "0.0";
            }
            else if (speed > 0 && speed < 10)
            {
              
                sogArray[7] = random.Next(1, 10).ToString("0.0", CultureInfo.InvariantCulture);
            }
            else if (speed >= 10 && speed < 15)
            {
               
                sogArray[7] = random.Next(5, 10).ToString("0.0", CultureInfo.InvariantCulture);
            }
            else if (speed >= 50 && speed < 121)
            {
               
                sogArray[7] = random.Next(10, 14).ToString("0.0", CultureInfo.InvariantCulture);
            }

            // Reconstruir los strings a partir de los arrays
            string updatedSog = string.Join(",", sogArray);

            return  updatedSog;
        }

        public static void InsertNewText(TextBox textBox, string text)
        {
            // Dividir el contenido del TextBox en líneas
            string[] texts = textBox.Text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            // Dividir el nuevo texto a insertar
            string[] compare = text.Trim().Split(',');
            string value = compare[0];

            // Banderas para verificar si se encontró una coincidencia
            bool isUpdated = false;

            for (int i = 0; i < texts.Length; i++)
            {
                string[] aux = texts[i].Trim().Split(',');

                // Comparar la primera parte de cada línea con el valor
                if (aux[0].Equals(value))
                {
                    texts[i] = text.Trim(); // Actualizar el texto correspondiente
                    isUpdated = true;
                    break; // Salir del bucle una vez encontrado
                }
            }
            /*
            // Si no se encontró el valor, agregar el nuevo texto al final
            if (!isUpdated)
            {
                var textsList = new List<string>(texts);
                textsList.Add(text.Trim());
                texts = textsList.ToArray();
            }
            */
            // Reasignar el contenido actualizado al TextBox
            textBox.Text = string.Join(Environment.NewLine, texts);
        }
    }
}