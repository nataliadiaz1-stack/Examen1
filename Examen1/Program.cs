using System;

namespace UnicaesGestionAcademica
{
    class Program
    {
        const int MAX_ESTUDIANTES = 500;
        const int MAX_ESTUDIANTES_CARRERA = 50;
        const int MAX_MATERIAS = 4;
        const int EVALUACIONES = 3;

        static bool[] activo = new bool[MAX_ESTUDIANTES];
        static string[] carnet = new string[MAX_ESTUDIANTES];
        static string[] nombre = new string[MAX_ESTUDIANTES];
        static int[] edad = new int[MAX_ESTUDIANTES];
        static char[] genero = new char[MAX_ESTUDIANTES];
        static string[] facultad = new string[MAX_ESTUDIANTES];
        static string[] carrera = new string[MAX_ESTUDIANTES];
        static int[] numMaterias = new int[MAX_ESTUDIANTES];
        static string[,] materias = new string[MAX_ESTUDIANTES, MAX_MATERIAS];
        static float[,,] notas = new float[MAX_ESTUDIANTES, MAX_MATERIAS, EVALUACIONES];
        static int[,,] asistencias = new int[MAX_ESTUDIANTES, MAX_MATERIAS, EVALUACIONES];
        static float[] promedioGeneral = new float[MAX_ESTUDIANTES];
        static float[] porcentajeAsistencia = new float[MAX_ESTUDIANTES];
        static bool[] aprobadoFinal = new bool[MAX_ESTUDIANTES];
        static int total = 0;

        static void Main(string[] args)
        {
            CargarDatosPrueba();
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("   SISTEMA DE GESTION ACADEMICA UNICAES");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Registrar nuevo estudiante\n2. Buscar estudiante por Carnet\n3. Modificar notas y asistencias" +
                    "\n4. Eliminar estudiante \n5. Generar Reportes Estadisticos\n6. Mostrar todos los estudiantes\n7. Salir");
                Console.WriteLine("==================================================");
                op = LeerInt("Seleccione el indice de una opcion: ", 1, 7);

                switch (op)
                {
                    case 1:
                        Console.Clear(); RegistrarEstudiante(); Pausar();
                        break;
                    case 2:
                        Console.Clear();
                        int idx = BuscarPorCarnet(LeerCarnet("Ingrese Carnet a buscar: "));
                        if (idx != -1) MostrarEstudiante(idx); else Console.WriteLine("Error: Estudiante no encontrado en el sistema.");
                        Pausar();
                        break;
                    case 3:
                        Console.Clear(); ModificarEstudiante(); Pausar();
                        break;
                    case 4:
                        Console.Clear(); EliminarEstudiante(); Pausar();
                        break;
                    case 5:
                        Console.Clear(); GenerarReportes(); Pausar();
                        break;
                    case 6:
                        Console.Clear(); MostrarTodosEstudiantes(); Pausar();
                        break;
                }
            } while (op != 7);
        }

        static string LeerCarnet(string msj)
        {
            string e; bool inv;
            do
            {
                inv = false; Console.Write(msj); e = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(e)) { Console.WriteLine("Error: No puede estar vacio."); inv = true; continue; }
                foreach (char c in e) if (!char.IsLetterOrDigit(c)) { inv = true; break; }
                if (inv) Console.WriteLine("Error: Solo letras y numeros.");
            } while (inv);
            return e.Trim().ToUpper();
        }

        static string LeerAlfanumerico(string msj)
        {
            string e; bool inv;
            do
            {
                inv = false; Console.Write(msj); e = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(e)) { Console.WriteLine("Error: No puede estar vacio."); inv = true; continue; }
                foreach (char c in e) if (!char.IsLetterOrDigit(c) && c != ' ') { inv = true; break; }
                if (inv) Console.WriteLine("Error: Ha ingresado un caracter no valido.");
            } while (inv);
            return e.Trim().ToUpper();
        }

        static string LeerNombre(string msj)
        {
            string e; bool inv;
            do
            {
                inv = false; Console.Write(msj); e = Console.ReadLine()!;
                if (string.IsNullOrWhiteSpace(e)) { Console.WriteLine("Error: No puede estar vacio."); inv = true; continue; }
                foreach (char c in e) if (!char.IsLetter(c) && c != ' ') { inv = true; break; }
                if (inv) Console.WriteLine("Error: Solo letras y espacios.");
            } while (inv);
            return e.Trim().ToUpper();
        }

        static int LeerInt(string msj, int min, int max)
        {
            int v; while (true) { Console.Write(msj); if (int.TryParse(Console.ReadLine(), out v) && v >= min && v <= max) 
                    return v; Console.WriteLine($"Error: Rango {min} - {max}."); }
        }

        static float LeerFloat(string msj, float min, float max)
        {
            float v;
            while (true)
            {
                Console.Write(msj); string e = Console.ReadLine()!;
                if (float.TryParse(e, out v) && v >= min && v <= max)
                {
                    int iDec = Math.Max(e.IndexOf('.'), e.IndexOf(','));
                    if (iDec != -1 && (e.Length - iDec - 1) > 3) Console.WriteLine("Error: Maximo 3 decimales."); else return v;
                }
                else Console.WriteLine($"Error: Rango {min:F1} - {max:F1}.");
            }
        }

        static void Pausar() { Console.WriteLine("\nPresione cualquier tecla para continuar..."); Console.ReadKey(); }

        static void CalcularMetricasEstudiante(int i)
        {
            float sN = 0; int sA = 0, tN = numMaterias[i] * EVALUACIONES;
            for (int m = 0; m < numMaterias[i]; m++) for (int p = 0; p < EVALUACIONES; p++) { sN += notas[i, m, p]; sA += asistencias[i, m, p]; }
            promedioGeneral[i] = sN / tN; porcentajeAsistencia[i] = ((float)sA / (tN * 10)) * 100f;
            aprobadoFinal[i] = (promedioGeneral[i] >= 6.0f && porcentajeAsistencia[i] >= 75.0f);
        }

        static int BuscarPorCarnet(string c)
        {
            for (int i = 0; i < total; i++) if (activo[i] && carnet[i] == c) return i; return -1;
        }

        static int ContarAlumnosPorCarrera(string c)
        {
            int ctd = 0; for (int i = 0; i < total; i++) if (activo[i] && carrera[i] == c) ctd++; return ctd;
        }

        static string SeleccionarFacultad()
        {
            string[] f = { "INGENIERIA Y ARQUITECTURA", "CIENCIAS DE LA SALUD", "CIENCIAS EMPRESARIALES", "CIENCIAS Y HUMANIDADES" };
            Console.WriteLine("\n--- SELECCION DE FACULTAD ---");
            for (int i = 0; i < f.Length; i++) Console.WriteLine($"{i + 1}. {f[i]}");
            return f[LeerInt("Seleccione el indice de una Facultad: ", 1, 4) - 1];
        }

        static string SeleccionarCarrera(string fac)
        {
            Console.WriteLine($"\n--- SELECCION DE CARRERA ({fac}) ---");
            string[] c = fac == "INGENIERIA Y ARQUITECTURA" ? new string[] { "INGENIERIA QUIMICA", "INGENIERIA MECANICA", "INGENIERIA EN DESARROLLO DE SOFTWARE", "INGENIERIA EN TELECOMUNICACIONES Y REDES", "ARQUITECTURA", "INGENIERIA CIVIL", "INGENIERIA EN SISTEMAS INFORMATICOS", "INGENIERIA AGRONOMICA", "INGENIERIA INDUSTRIAL", "INGENIERIA ELECTRICA" } :
                         fac == "CIENCIAS DE LA SALUD" ? new string[] { "DOCTORADO EN MEDICINA", "LICENCIATURA EN ENFERMERIA", "TECNICO EN ENFERMERIA", "LICENCIATURA EN NUTRICION Y DIETETICA", "LICENCIATURA EN QUIMICA Y FARMACIA" } :
                         fac == "CIENCIAS EMPRESARIALES" ? new string[] { "LICENCIATURA EN ADMINISTRACION DE EMPRESAS", "LICENCIATURA EN CONTADURIA PUBLICA", "LICENCIATURA EN MERCADEO Y NEGOCIOS INTERNACIONALES", "LICENCIATURA EN GESTION DE NEGOCIOS DIGITALES", "LICENCIATURA EN RELACIONES INTERNACIONALES Y COMERCIO EXTERIOR", "LICENCIATURA EN GASTRONOMIA Y HOSTELERIA" } :
                         new string[] { "LICENCIATURA EN DISENO GRAFICO PUBLICITARIO", "LICENCIATURA EN CIENCIAS JURIDICAS", "LICENCIATURA EN PERIODISMO Y COMUNICACION AUDIOVISUAL", "LICENCIATURA EN IDIOMA INGLES", "LICENCIATURA EN CIENCIAS RELIGIOSAS" };

            for (int i = 0; i < c.Length; i++) Console.WriteLine($"{i + 1}. {c[i]}");
            return c[LeerInt("Seleccione el indice de una Carrera: ", 1, c.Length) - 1];
        }

        static void RegistrarEstudiante()
        {
            if (total >= MAX_ESTUDIANTES) { Console.WriteLine("Error: Limite global alcanzado."); return; }
            Console.WriteLine("--- REGISTRO DE ESTUDIANTE ---");

            string fac = SeleccionarFacultad(), car = SeleccionarCarrera(fac);
            if (ContarAlumnosPorCarrera(car) >= MAX_ESTUDIANTES_CARRERA) { Console.WriteLine("Error: Cupo lleno en esta carrera."); return; }

            Console.WriteLine("\n--- DATOS ---");
            string carTemp = LeerCarnet("Carnet: ");
            if (BuscarPorCarnet(carTemp) != -1) { Console.WriteLine("Error: El carnet ya existe en el sistema."); return; }

            int i = total; carnet[i] = carTemp; facultad[i] = fac; carrera[i] = car;
            nombre[i] = LeerNombre("Nombre Completo: "); edad[i] = LeerInt("Edad (17 - 80): ", 17, 80);
            while (true)
            {
                Console.Write("Genero (M/F): "); genero[i] = Console.ReadLine()!.ToUpper().PadRight(1)[0];
                if (genero[i] == 'M' || genero[i] == 'F') break;
                Console.WriteLine("Error: M o F.");
            }

            numMaterias[i] = LeerInt("\nMaterias a inscribir (3 - 4): ", 3, 4);
            for (int m = 0; m < numMaterias[i]; m++)
            {
                materias[i, m] = LeerAlfanumerico($"  Materia {m + 1}: ");
                for (int p = 0; p < EVALUACIONES; p++) { notas[i, m, p] = LeerFloat($"    Nota Periodo{p + 1} (0-10): ", 0, 10); asistencias[i, m, p] = LeerInt($"    Asistencia Periodo{p + 1} (0-10): ", 0, 10); }
            }
            activo[i] = true; CalcularMetricasEstudiante(i); total++; Console.WriteLine("\nEstudiante registrado exitosamente.");
        }

        static void MostrarEstudiante(int i)
        {
            Console.WriteLine($"\n--------------------------------------------------\n CARNET: {carnet[i],-12} " +
                $"| NOMBRE: {nombre[i]}\n EDAD: {edad[i],-14} | GENERO: {genero[i]}" +
                $"\n FACULTAD: {facultad[i]}\n CARRERA: {carrera[i]}\n PROMEDIO: {promedioGeneral[i]:F2} " +
                $"| ASISTENCIA: {porcentajeAsistencia[i]:F2}%\n ESTADO: {(aprobadoFinal[i] ? "APROBADO" : (promedioGeneral[i] >= 6f ? "REPROBADO (Asistencia)" : "REPROBADO (Notas)"))}" +
                $"\n DETALLE:");
            for (int m = 0; m < numMaterias[i]; m++)
            {
                int sA = 0; Console.Write($"  * {materias[i, m],-20} -> Notas: [");
                for (int p = 0; p < EVALUACIONES; p++) { Console.Write($"{notas[i, m, p]:F1}" + (p < 2 ? ", " : "")); sA += asistencias[i, m, p]; }
                Console.WriteLine($"] | Asistencia: {sA}/30");
            }
        }

        static void MostrarTodosEstudiantes()
        {
            if (total == 0) { Console.WriteLine("No hay estudiantes registrados en el sistema."); return; }
            Console.WriteLine("                         LISTADO GENERAL DE ESTUDIANTES " +
                "\n=====================================================================================" +
                "\nCARNET     | NOMBRE               | CARRERA                        | ESTADO" +
                "\n-------------------------------------------------------------------------------------");
            for (int i = 0; i < total; i++) 
                if (activo[i]) Console.WriteLine($"{carnet[i],-10} | {(nombre[i].Length > 17 ? nombre[i].Substring(0, 17) + "..." : nombre[i]),-20} | {(carrera[i].Length > 27 ? carrera[i].Substring(0, 27) + "..." : carrera[i]),-30} | {(aprobadoFinal[i] ? "APROBADO" : "REPROBADO"),-15}");
        }

        static void ModificarEstudiante()
        {
            int i = BuscarPorCarnet(LeerCarnet("Ingrese carnet a modificar: "));
            if (i == -1) { Console.WriteLine("Error: Estudiante no encontrado en el sistema."); return; }
            for (int m = 0; m < numMaterias[i]; m++) { Console.WriteLine($"Materia: {materias[i, m]}"); 
                for (int p = 0; p < EVALUACIONES; p++) { notas[i, m, p] = LeerFloat($"  Nota Periodo{p + 1}: ", 0, 10); asistencias[i, m, p] = LeerInt($"  Asistencia Periodo{p + 1}: ", 0, 10); } }
            CalcularMetricasEstudiante(i); Console.WriteLine("Actualizado correctamente.");
        }

        static void EliminarEstudiante()
        {
            int idx = BuscarPorCarnet(LeerCarnet("Ingrese carnet a eliminar: "));
            if (idx == -1) { Console.WriteLine("Error: Estudiante no encontrado en el sistema."); return; }
            for (int i = idx; i < total - 1; i++)
            {
                activo[i] = activo[i + 1]; carnet[i] = carnet[i + 1]; nombre[i] = nombre[i + 1]; edad[i] = edad[i + 1]; genero[i] = genero[i + 1]; facultad[i] = facultad[i + 1]; carrera[i] = carrera[i + 1]; numMaterias[i] = numMaterias[i + 1]; promedioGeneral[i] = promedioGeneral[i + 1]; porcentajeAsistencia[i] = porcentajeAsistencia[i + 1]; aprobadoFinal[i] = aprobadoFinal[i + 1];
                for (int m = 0; m < MAX_MATERIAS; m++) { materias[i, m] = materias[i + 1, m]; 
                    for (int p = 0; p < EVALUACIONES; p++) { notas[i, m, p] = notas[i + 1, m, p]; asistencias[i, m, p] = asistencias[i + 1, m, p]; } }
            }
            activo[--total] = false; Console.WriteLine("Estudiante eliminado correctamente.");
        }

        static void GenerarReportes()
        {
            if (total == 0) { Console.WriteLine("No hay datos registrados para generar reportes."); return; }

            int[] rank = new int[total]; for (int i = 0; i < total; i++) rank[i] = i;
            for (int i = 0; i < total - 1; i++) for (int j = 0; j < total - i - 1; j++)
            {
                int a = rank[j], b = rank[j + 1];
                if (promedioGeneral[a] < promedioGeneral[b] || (promedioGeneral[a] == promedioGeneral[b] && porcentajeAsistencia[a] < porcentajeAsistencia[b])) { rank[j] = b; rank[j + 1] = a; }
            }

            GenerarBloqueReporte(rank, "UNIVERSIDAD", "UNICAES");
            string[] facs = new string[total], cars = new string[total]; int nF = 0, nC = 0;
            for (int i = 0; i < total; i++)
            {
                bool eF = false, eC = false;
                for (int j = 0; j < nF; j++) if (facs[j] == facultad[i]) eF = true;
                for (int j = 0; j < nC; j++) if (cars[j] == carrera[i]) eC = true;
                if (!eF) facs[nF++] = facultad[i]; if (!eC) cars[nC++] = carrera[i];
            }
            for (int i = 0; i < nF; i++) GenerarBloqueReporte(rank, "FACULTAD", facs[i]);
            for (int i = 0; i < nC; i++) GenerarBloqueReporte(rank, "CARRERA", cars[i]);
        }

        static void GenerarBloqueReporte(int[] rank, string amb, string val)
        {
            int n = 0, h = 0, m = 0, ap = 0, rN = 0, rA = 0; float sN = 0, nA = -1f, nB = 11f; int mej = -1, peo = -1;
            for (int r = 0; r < total; r++)
            {
                int i = rank[r];
                if (amb == "UNIVERSIDAD" || (amb == "FACULTAD" && facultad[i] == val) || (amb == "CARRERA" && carrera[i] == val))
                {
                    n++; sN += promedioGeneral[i]; if (genero[i] == 'M') h++; else m++;
                    if (aprobadoFinal[i]) ap++; else if (promedioGeneral[i] >= 6f) rA++; else rN++;
                    if (promedioGeneral[i] > nA) nA = promedioGeneral[i]; if (promedioGeneral[i] < nB) nB = promedioGeneral[i];
                    if (mej == -1) mej = i; peo = i;
                }
            }
            if (n == 0) return;
            string saltoLinea = amb == "UNIVERSIDAD" ? "" : "\n";
            Console.WriteLine($"{saltoLinea} REPORTE DE {amb}: {val} \n=======================================================" +
                $"\n  [1] POBLACION: {n} (Hombres: {h} | Mujeres: {m})\n  [2] NOTAS: Promedio Global: {(sN / n):F2} | Max: {nA:F2} | Min: {nB:F2}" +
                $"\n  [3] APROBADOS: {ap} ({(ap * 100f / n):F2}%) | REPROBADOS: {rN + rA} (Por notas: {rN}, Por Asist: {rA})" +
                $"\n  [4] MEJOR: {nombre[mej]} ({promedioGeneral[mej]:F2}) | PEOR: {nombre[peo]} ({promedioGeneral[peo]:F2})\n  [5] TOP 3 ACADEMICO:");
            for (int r = 0, top = 0; r < total && top < 3; r++)
            {
                int i = rank[r];
                if (amb == "UNIVERSIDAD" || (amb == "FACULTAD" && facultad[i] == val) || (amb == "CARRERA" && carrera[i] == val)) Console.WriteLine($"      {++top}. {nombre[i],-22} | Prom: {promedioGeneral[i]:F2} | Asist: {porcentajeAsistencia[i]:F2}%");
            }
            if (amb == "CARRERA")
            {
                Console.WriteLine("  [6] RANKING COMPLETO DE CARRERA:");
                for (int r = 0, rk = 1; r < total; r++)
                {
                    int i = rank[r];
                    if (carrera[i] == val) Console.WriteLine($"      {rk++}. {nombre[i],-22} | Prom: {promedioGeneral[i]:F2}");
                }
            }
        }

        static void InsertarPrueba(string car, string nom, int ed, char g, string fac, string ca, float n, int a)
        {
            int i = total; activo[i] = true; carnet[i] = car; nombre[i] = nom; edad[i] = ed; genero[i] = g; facultad[i] = fac; carrera[i] = ca; numMaterias[i] = 3;
            materias[i, 0] = "PROG I"; materias[i, 1] = "BDD"; materias[i, 2] = "MATE I";
            for (int m = 0; m < 3; m++) for (int p = 0; p < 3; p++) { notas[i, m, p] = n; asistencias[i, m, p] = a; }
            CalcularMetricasEstudiante(i); total++;
        }

        static void CargarDatosPrueba()
        {
            InsertarPrueba("2024001", "CARLOS PEREZ", 21, 'M', "INGENIERIA Y ARQUITECTURA", "INGENIERIA EN DESARROLLO DE SOFTWARE", 8.5f, 9);
            InsertarPrueba("2024002", "MARIA RODRIGUEZ", 20, 'F', "INGENIERIA Y ARQUITECTURA", "INGENIERIA EN SISTEMAS INFORMATICOS", 8.5f, 2);
            InsertarPrueba("2024003", "JUAN GOMEZ", 22, 'M', "CIENCIAS DE LA SALUD", "DOCTORADO EN MEDICINA", 7.0f, 8);
        }
    }
}