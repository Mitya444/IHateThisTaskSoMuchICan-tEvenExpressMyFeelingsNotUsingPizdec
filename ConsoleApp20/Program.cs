using System;

char[,] field = new char[3, 3];
int moves = 0;
char num = '1';
char currentPlayer = 'X';
bool win = false;

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        field[i, j] = num;
        num++;
    }
}

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
        Console.Write(field[i, j] + " ");
    Console.WriteLine();
}

while (moves < 9 && win != true)
{
    int turn;
    bool success = false;

    while (success != true)
    {
        Console.WriteLine($"Player {currentPlayer} enter number from 1 to 9");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out turn) || turn < 1 || turn > 9)
        {
            Console.WriteLine("Error, enter number from 1 to 9");
            continue;
        }

        switch (turn)
        {
            case 1:
                if (field[0, 0] == 'X' || field[0, 0] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[0, 0] = currentPlayer; success = true; }
                break;

            case 2:
                if (field[0, 1] == 'X' || field[0, 1] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[0, 1] = currentPlayer; success = true; }
                break;

            case 3:
                if (field[0, 2] == 'X' || field[0, 2] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[0, 2] = currentPlayer; success = true; }
                break;

            case 4:
                if (field[1, 0] == 'X' || field[1, 0] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[1, 0] = currentPlayer; success = true; }
                break;

            case 5:
                if (field[1, 1] == 'X' || field[1, 1] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[1, 1] = currentPlayer; success = true; }
                break;

            case 6:
                if (field[1, 2] == 'X' || field[1, 2] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[1, 2] = currentPlayer; success = true; }
                break;

            case 7:
                if (field[2, 0] == 'X' || field[2, 0] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[2, 0] = currentPlayer; success = true; }
                break;

            case 8:
                if (field[2, 1] == 'X' || field[2, 1] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[2, 1] = currentPlayer; success = true; }
                break;

            case 9:
                if (field[2, 2] == 'X' || field[2, 2] == 'O')
                    Console.WriteLine("Error, cell is already taken");
                else { field[2, 2] = currentPlayer; success = true; }
                break;
        }
    }

    moves++;

    for (int i = 0; i < 3; i++)
    {
        for (int j = 0; j < 3; j++)
            Console.Write(field[i, j] + " ");
        Console.WriteLine();
    }

    if (
        (field[0, 0] == currentPlayer && field[0, 1] == currentPlayer && field[0, 2] == currentPlayer) ||
        (field[1, 0] == currentPlayer && field[1, 1] == currentPlayer && field[1, 2] == currentPlayer) ||
        (field[2, 0] == currentPlayer && field[2, 1] == currentPlayer && field[2, 2] == currentPlayer) ||

        (field[0, 0] == currentPlayer && field[1, 0] == currentPlayer && field[2, 0] == currentPlayer) ||
        (field[0, 1] == currentPlayer && field[1, 1] == currentPlayer && field[2, 1] == currentPlayer) ||
        (field[0, 2] == currentPlayer && field[1, 2] == currentPlayer && field[2, 2] == currentPlayer) ||

        (field[0, 0] == currentPlayer && field[1, 1] == currentPlayer && field[2, 2] == currentPlayer) ||
        (field[0, 2] == currentPlayer && field[1, 1] == currentPlayer && field[2, 0] == currentPlayer)
       )
    {
        Console.WriteLine($"player {currentPlayer} win");
        win = true;
        break;
    }

    if (currentPlayer == 'X')
    {
        currentPlayer = 'O';
    }
    else
    {
        currentPlayer = 'X';
    }

}

if (win != true)
{
    Console.WriteLine("draw");
}
