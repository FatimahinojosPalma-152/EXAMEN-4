
/*
 5. Grafo mediante listas de adyacencia (20 puntos)
Enunciado del examen:

Desarrolla un programa de consola en C# que:
- Represente un grafo no dirigido mediante listas de adyacencia.
- Permita agregar vértices y aristas.
- Muestre los vecinos de un vértice indicado.
- Implemente recorrido en profundidad (DFS) y recorrido en anchura (BFS).
- Explique brevemente la diferencia entre DFS y BFS.
A) Explicación del funcionamiento
El programa utiliza un grafo no dirigido, lo que significa que las conexiones entre los vértices funcionan en ambos sentidos.

Se utilizará un diccionario de C#:

Dictionary<int, List<int>>

Esta estructura permite almacenar cada vértice y una lista con todos sus vecinos.

Ejemplo de representación:
Ejemplo de grafo

(ESUNA IMAGEN EN EL PDF)

Lista de adyacencia:
Vértice	Vecinos
1	2, 4
2	1, 3
3	2, 4
4	1, 3


Por ejemplo, el vértice 1 está conectado con los vértices 2 y 4. Al ser un grafo no dirigido, el vértice 2 también reconoce al 1 como vecino.
B) Código completo en C#*/


using System;
using System.Collections.Generic;

class Grafo
{
    // LISTA DE ADYACENCIA
    private Dictionary<int, List<int>> adyacencia =
        new Dictionary<int, List<int>>();

    // AGREGAR UN VERTICE
    public void AgregarVertice(int vertice)
    {
        if (!adyacencia.ContainsKey(vertice))
        {
            adyacencia[vertice] = new List<int>();
            Console.WriteLine("Vertice agregado correctamente.");
        }
        else
        {
            Console.WriteLine("El vertice ya existe.");
        }
    }

    // AGREGAR UNA ARISTA NO DIRIGIDA
    public void AgregarArista(int origen, int destino)
    {
        // Crear los vertices si no existen
        if (!adyacencia.ContainsKey(origen))
        {
            adyacencia[origen] = new List<int>();
        }

        if (!adyacencia.ContainsKey(destino))
        {
            adyacencia[destino] = new List<int>();
        }

        // Evitar aristas duplicadas
        if (adyacencia[origen].Contains(destino))
        {
            Console.WriteLine("La arista ya existe.");
            return;
        }

        // Conectar ambos vertices
        adyacencia[origen].Add(destino);

        // Evitar agregar dos veces un bucle
        if (origen != destino)
        {
            adyacencia[destino].Add(origen);
        }

        Console.WriteLine("Arista agregada correctamente.");
    }

    // MOSTRAR LOS VECINOS DE UN VERTICE
    public void MostrarVecinos(int vertice)
    {
        if (!adyacencia.ContainsKey(vertice))
        {
            Console.WriteLine("El vertice no existe.");
            return;
        }

        Console.Write("Vecinos del vertice " + vertice + ": ");

        if (adyacencia[vertice].Count == 0)
        {
            Console.WriteLine("No tiene vecinos.");
            return;
        }

        foreach (int vecino in adyacencia[vertice])
        {
            Console.Write(vecino + " ");
        }

        Console.WriteLine();
    }

    // RECORRIDO EN PROFUNDIDAD (DFS)
    public void DFS(int inicio)
    {
        if (!adyacencia.ContainsKey(inicio))
        {
            Console.WriteLine("El vertice inicial no existe.");
            return;
        }

        HashSet<int> visitados = new HashSet<int>();

        Console.Write("Recorrido DFS: ");

        DFSRecursivo(inicio, visitados);

        Console.WriteLine();
    }

    private void DFSRecursivo(int vertice, HashSet<int> visitados)
    {
        visitados.Add(vertice);

        Console.Write(vertice + " ");

        foreach (int vecino in adyacencia[vertice])
        {
            if (!visitados.Contains(vecino))
            {
                DFSRecursivo(vecino, visitados);
            }
        }
    }

    // RECORRIDO EN ANCHURA (BFS)
    public void BFS(int inicio)
    {
        if (!adyacencia.ContainsKey(inicio))
        {
            Console.WriteLine("El vertice inicial no existe.");
            return;
        }

        HashSet<int> visitados = new HashSet<int>();
        Queue<int> cola = new Queue<int>();

        visitados.Add(inicio);
        cola.Enqueue(inicio);

        Console.Write("Recorrido BFS: ");

        while (cola.Count > 0)
        {
            int actual = cola.Dequeue();

            Console.Write(actual + " ");

            foreach (int vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    visitados.Add(vecino);
                    cola.Enqueue(vecino);
                }
            }
        }

        Console.WriteLine();
    }

    // MOSTRAR TODO EL GRAFO
    public void MostrarGrafo()
    {
        Console.WriteLine("\nLista de adyacencia:");

        foreach (var elemento in adyacencia)
        {
            Console.Write(elemento.Key + " -> ");

            foreach (int vecino in elemento.Value)
            {
                Console.Write(vecino + " ");
            }

            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();
        int opcion;

        do
        {
            Console.WriteLine("\n========== MENU DE GRAFOS ==========");
            Console.WriteLine("1. Agregar vertice");
            Console.WriteLine("2. Agregar arista");
            Console.WriteLine("3. Mostrar vecinos de un vertice");
            Console.WriteLine("4. Recorrido en profundidad (DFS)");
            Console.WriteLine("5. Recorrido en anchura (BFS)");
            Console.WriteLine("6. Mostrar grafo completo");
            Console.WriteLine("7. Salir");
            Console.Write("Selecciona una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: ingresa una opcion valida.");
                opcion = 0;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingresa el vertice: ");

                    if (int.TryParse(Console.ReadLine(), out int vertice))
                    {
                        grafo.AgregarVertice(vertice);
                    }
                    else
                    {
                        Console.WriteLine("Error: ingresa un numero entero.");
                    }
                    break;

                case 2:
                    Console.Write("Ingresa el vertice de origen: ");

                    if (!int.TryParse(Console.ReadLine(), out int origen))
                    {
                        Console.WriteLine("Origen no valido.");
                        break;
                    }

                    Console.Write("Ingresa el vertice de destino: ");

                    if (!int.TryParse(Console.ReadLine(), out int destino))
                    {
                        Console.WriteLine("Destino no valido.");
                        break;
                    }

                    grafo.AgregarArista(origen, destino);
                    break;

                case 3:
                    Console.Write("Ingresa el vertice: ");

                    if (int.TryParse(Console.ReadLine(), out int consultar))
                    {
                        grafo.MostrarVecinos(consultar);
                    }
                    else
                    {
                        Console.WriteLine("Error: ingresa un numero entero.");
                    }
                    break;

                case 4:
                    Console.Write("Ingresa el vertice inicial: ");

                    if (int.TryParse(Console.ReadLine(), out int inicioDFS))
                    {
                        grafo.DFS(inicioDFS);
                    }
                    else
                    {
                        Console.WriteLine("Error: ingresa un numero entero.");
                    }
                    break;

                case 5:
                    Console.Write("Ingresa el vertice inicial: ");

                    if (int.TryParse(Console.ReadLine(), out int inicioBFS))
                    {
                        grafo.BFS(inicioBFS);
                    }
                    else
                    {
                        Console.WriteLine("Error: ingresa un numero entero.");
                    }
                    break;

                case 6:
                    grafo.MostrarGrafo();
                    break;

                case 7:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 7);
    }
}




/*Copia el siguiente código en el archivo Program.cs de un segundo proyecto de consola en Visual Studio.
C) Explicación de los métodos utilizados
Método	Función
AgregarVertice()	Incorpora un nuevo vértice al grafo.
AgregarArista()	Conecta dos vértices en ambos sentidos.
MostrarVecinos()	Muestra los vértices conectados a uno indicado.
DFS()	Inicia el recorrido en profundidad.
DFSRecursivo()	Visita los vértices avanzando por cada camino.
BFS()	Inicia el recorrido en anchura.
MostrarGrafo()	Imprime toda la lista de adyacencia.

¿Qué estructuras adicionales utiliza?
- Dictionary: almacena los vértices y sus conexiones.
- List: guarda los vecinos de cada vértice.
- HashSet: registra los vértices que ya fueron visitados para evitar repetirlos.
- Queue: permite realizar el recorrido BFS utilizando una cola.

 D) Diferencia entre DFS y BFS
DFS: búsqueda en profundidad
Depth First Search
Este recorrido explora un camino lo más profundo posible antes de regresar y explorar otros caminos. Utiliza recursividad en este programa.

BFS: búsqueda en anchura
Breadth First Search
Este recorrido visita primero los vértices vecinos del punto inicial y después continúa con los siguientes niveles. Utiliza una cola para organizar los vértices pendientes.

DFS                                      	BFS
Profundiza en un camino.	           Avanza por niveles.
Utiliza recursividad.	               Utiliza una cola.
Explora primero una rama.	           Explora primero los vecinos cercanos.*/