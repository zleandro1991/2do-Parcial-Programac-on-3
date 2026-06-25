using System;
using System.Collections.Generic;
using System.Linq;

namespace _2doParcialProgramacion3 
{
    public class SimuladorDron
    {
        private int _n;
        private int totalAlcanzables; 
        private int[,] _tablero;
        private List<(int x, int y)> _movimientos = new List<(int x, int y)>();

        public SimuladorDron(int n, int total)
        {
            _n = n;
            totalAlcanzables = total;
            _tablero = new int[n, n];
        }

        public bool Resolver(int x, int y, int paso)
        {
            _tablero[x, y] = paso;
            _movimientos.Add((x, y));

            if (paso == totalAlcanzables) return true;

            var candidatos = ObtenerCandidatosOrdenadosPorGrado(x, y);
            foreach (var c in candidatos)
            {
                if (Resolver(c.x, c.y, paso + 1)) return true;
            }

            _tablero[x, y] = 0;
            _movimientos.RemoveAt(_movimientos.Count - 1);
            return false;
        }

        public List<(int x, int y)> ObtenerMovimientos() => _movimientos;

        private List<(int x, int y)> ObtenerCandidatosOrdenadosPorGrado(int x, int y)
{
    // Los 8 posibles saltos de un caballo (patrón 2x1)
    int[] dx = { 2, 2, -2, -2, 1, 1, -1, -1 };
    int[] dy = { 1, -1, 1, -1, 2, -2, 2, -2 };
    
    var candidatos = new List<(int x, int y, int grado)>();

    for (int i = 0; i < 8; i++)
    {
        int nx = x + dx[i];
        int ny = y + dy[i];

        // 1. Validar límites y que no haya sido visitado
        if (nx >= 0 && nx < _n && ny >= 0 && ny < _n && _tablero[nx, ny] == 0)
        {
            // 2. Calcular el grado (cuántas salidas tiene esta nueva posición)
            int grado = 0;
            for (int j = 0; j < 8; j++)
            {
                int nnx = nx + dx[j];
                int nny = ny + dy[j];
                if (nnx >= 0 && nnx < _n && nny >= 0 && nny < _n && _tablero[nnx, nny] == 0)
                    grado++;
            }
            candidatos.Add((nx, ny, grado));
        }
    }

    // 3. Heurística: retornar candidatos ordenados por menor grado (clave para el éxito)
    return candidatos.OrderBy(c => c.grado).Select(c => (c.x, c.y)).ToList();
}

    }
}

