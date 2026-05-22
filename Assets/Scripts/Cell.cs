using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public partial class Cell : MonoBehaviour, IPointerDownHandler
{
    public bool isMine; // Bu hücre mayýn mý?
    public TMP_Text label;
    public bool isRevealed; // Oyuncu burayý açtý mý?
    public int neighborMines;
    public int x, y;// Etrafýndaki toplam mayýn sayýsý
    public bool isFlagged;

    // Hücreye týklandýðýnda ne olacaðýný belirleyen Unity fonksiyonu
    void Start()
    {
        if (label != null)
        {
            label.text = ""; // Oyun baþlar baþlamaz yazýyý temizle
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        // SOL TIK: Hücreyi aç
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (isFlagged) return; // Bayrak varsa açýlmasýn
            Reveal();
        }
        // SAÐ TIK: Bayrak koy/kaldýr
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (isRevealed) return; // Zaten açýlmýþsa bayrak konmasýn

            ToggleFlag();
        }
    }
    void ToggleFlag()
    {
        isFlagged = !isFlagged;

        if (isFlagged)
        {
            GetComponent<SpriteRenderer>().color = Color.orange; // Bayrak yerine þimdilik turuncu yapalým
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.white; // Geri al
        }
    }
    public void Reveal()
    {
        if (GridManager.instance.isGameOver || isRevealed || isFlagged) return;
        if (isRevealed) return;
        isRevealed = true;

        if (isMine)
        {
            GetComponent<SpriteRenderer>().color = Color.red;
            GridManager.instance.GameOver();
            // Buraya "Oyun Bitti" mantýðý gelecek
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.gray;

            GridManager.instance.CellRevealed();

            if (neighborMines > 0)
            {
                label.text = neighborMines.ToString();
            }
            else
            {
                label.text = "";
                // EÐER 0 ise, GridManager'a komþularýmý açmasýný söylüyorum
                GridManager.instance.RevealNeighbors(x, y);
            }
        }
    }

    // Bu fonksiyon GridManager'daki mantýða benzer þekilde komþularý bulur ve onlarý da açar
    private void RevealNeighbors()
    {
        // GridManager'daki grid referansýna ulaþmamýz lazým. 
        // Þimdilik en basit yoluyla GridManager'ý bulup oradaki fonksiyonu tetikleyebiliriz.
        // (Bunu daha profesyonel yapmak için GridManager'ý "Static" yapabiliriz)
    }
    public void ShowMine()
    {
        GetComponent<SpriteRenderer>().color = Color.red;
    }
}