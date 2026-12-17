
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RejestracjaKart
{
    public partial class MainWindow : Window
    {
        private List<AccessCard> cards = new List<AccessCard>();

        public MainWindow()
        {
            InitializeComponent();
        }

        // GENEROWANIE KARTY

        private void btnGenerate_Click(
            object sender,
            RoutedEventArgs e)
        {
            string fullName = txtFullName.Text.Trim();

            // Sprawdzenie imienia i nazwiska

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Podaj imię i nazwisko uczestnika.",
                    "Błąd walidacji",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Sprawdzenie liczby dni

            if (!int.TryParse(txtDays.Text, out int days)
                || days < 1 || days > 365)
            {
                MessageBox.Show(
                    "Podaj poprawną liczbę dni z zakresu 1-365.",
                    "Błąd walidacji",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Pobranie wybranej roli

            string role =
                (cmbRole.SelectedItem as ComboBoxItem)?.Content.ToString()
                ?? "Uczeń";

            // Utworzenie obiektu karty

            AccessCard card = new AccessCard(
                fullName,
                role,
                days,
                chkAdminRights.IsChecked == true,
                chkLabNetwork.IsChecked == true
            );

            // Dodanie do kolekcji

            cards.Add(card);

            // Odświeżenie listy

            lstCards.Items.Add(card);

            // Kopiowanie kodu do schowka

            if (chkCopyCode.IsChecked == true)
            {
                Clipboard.SetText(card.AccessCode);

                MessageBox.Show(
                    "Kod dostępu skopiowano do schowka.",
                    "Informacja",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

            // Przywrócenie formularza

            txtFullName.Clear();
            txtDays.Text = "1";
            cmbRole.SelectedIndex = 0;

            chkAdminRights.IsChecked = false;
            chkLabNetwork.IsChecked = false;

            txtFullName.Focus();
        }

        // ZMIANA ZAZNACZENIA NA LIŚCIE

        private void lstCards_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            AccessCard card = lstCards.SelectedItem as AccessCard;

            if (card == null)
            {
                txtDetails.Text = "Wybierz kartę z listy.";
                return;
            }

            txtDetails.Text =
                $"Imię i nazwisko: {card.FullName}\n" +
                $"Rola: {card.Role}\n" +
                $"Liczba dni: {card.Days}\n" +
                $"Uprawnienia administracyjne: " +
                $"{(card.HasAdminRights ? "Tak" : "Nie")}\n" +
                $"Dostęp do sieci LAN: " +
                $"{(card.HasLabNetwork ? "Tak" : "Nie")}\n" +
                $"Kod dostępu: {card.AccessCode}";
        }

        // USUWANIE KARTY

        private void btnRemove_Click(
            object sender,
            RoutedEventArgs e)
        {
            AccessCard card = lstCards.SelectedItem as AccessCard;

            if (card == null)
            {
                MessageBox.Show(
                    "Zaznacz kartę, którą chcesz usunąć.",
                    "Informacja",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            cards.Remove(card);
            lstCards.Items.Remove(card);

            txtDetails.Text = "Wybierz kartę z listy.";
        }

        // EKSPORT DO PLIKU TXT

        private void btnExport_Click(
            object sender,
            RoutedEventArgs e)
        {
            string filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "karty_dostepu.txt");

            try
            {
                List<string> lines = new List<string>();

                lines.Add("LISTA KART DOSTĘPU");
                lines.Add("==========================");
                lines.Add("");

                foreach (AccessCard card in cards)
                {
                    lines.Add(card.ToString());

                    lines.Add(
                        $"Uprawnienia administracyjne: " +
                        $"{(card.HasAdminRights ? "Tak" : "Nie")}");

                    lines.Add(
                        $"Dostęp do sieci LAN: " +
                        $"{(card.HasLabNetwork ? "Tak" : "Nie")}");

                    lines.Add("");
                }

                File.WriteAllLines(filePath, lines);

                MessageBox.Show(
                    $"Zapisano {cards.Count} rekordów.\n" +
                    $"Plik: {filePath}",
                    "Eksport zakończony",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Błąd podczas zapisywania pliku: " + ex.Message,
                    "Błąd",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
