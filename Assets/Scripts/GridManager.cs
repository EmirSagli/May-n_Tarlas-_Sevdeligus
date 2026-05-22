using UnityEngine;
using TMPro;

public class GridManager : MonoBehaviour
{
    public int width = 10;
    public int height = 10;
    public int mineCount = 10; // Yerleþtirilecek mayýn sayýsý
    public GameObject cellPrefab;
    public static GridManager instance;
    public bool isGameOver = false;
    public TMP_Text gameOverText;
    private int revealedSafeCells = 0;
    private int totalSafeCells;

    private Cell[,] grid; // Tüm hücreleri bu 2D dizide tutacaðýz

    void Start()
    {
        if (gameOverText != null) gameOverText.gameObject.SetActive(false);
        CreateGrid();
        PlaceMines();
        CalculateNeighbors();
        void CalculateNeighbors()
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y].isMine) continue; // Eðer kendisi mayýnsa saymaya gerek yok

                    int minesCount = 0;

                    // Etraftaki 3x3'lük alaný kontrol et (x-1'den x+1'e, y-1'den y+1'e)
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            int checkX = x + i;
                            int checkY = y + j;

                            // Izgara sýnýrlarý dýþýna çýkmadýðýmýzdan emin olalým
                            if (checkX >= 0 && checkX < width && checkY >= 0 && checkY < height)
                            {
                                if (grid[checkX, checkY].isMine) minesCount++;
                            }
                        }
                    }

                    grid[x, y].neighborMines = minesCount;
                }
            }
        }
    }
    void Awake()
    {
        instance = this;
    }
    public void GameOver()
    {
        isGameOver = true;

        if (gameOverText != null)
        {
            gameOverText.text = "KAYBETTÝN!";
            gameOverText.color = Color.red;
            gameOverText.gameObject.SetActive(true);
        }

        // Tüm mayýnlarý göster
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y].isMine)
                {
                    grid[x, y].ShowMine();
                }
            }
        }
    }
    public void CellRevealed()
    {
        revealedSafeCells++;

        // Eðer açýlan güvenli hücre sayýsý, toplam güvenli hücre sayýsýna ulaþýrsa:
        if (revealedSafeCells >= totalSafeCells && !isGameOver)
        {
            GameWon();
        }
    }

    public void GameWon()
    {
        isGameOver = true;

        if (gameOverText != null)
        {
            gameOverText.text = "KAZANDIN!";
            gameOverText.color = Color.green;
            gameOverText.gameObject.SetActive(true);
        }

        // (Opsiyonel) Kalan tüm mayýnlara otomatik bayrak koyabilirsin
    }

    void CreateGrid()
    {
        grid = new Cell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float spacing = 1.1f;
                GameObject newCell = Instantiate(cellPrefab, new Vector3(x*spacing, y*spacing, 0), Quaternion.identity);
                Cell cellScript = newCell.GetComponent<Cell>();

                // Koordinatlarý hücreye aktarýyoruz
                cellScript.x = x;
                cellScript.y = y;

                grid[x, y] = cellScript;
            }
        }
    }

    void PlaceMines()
    {
        int placedMines = 0;
        while (placedMines < mineCount)
        {
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            if (!grid[x, y].isMine)
            {
                grid[x, y].isMine = true;
                placedMines++;
            }
        }
    }
    public void RevealNeighbors(int x, int y)
    {
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int checkX = x + i;
                int checkY = y + j;

                // Sýnýrlarý kontrol et ve hücreyi aç
                if (checkX >= 0 && checkX < width && checkY >= 0 && checkY < height)
                {
                    grid[checkX, checkY].Reveal();
                }
            }
        }
    }
    
}