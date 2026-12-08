using System.Windows;
using System.Windows.Controls;

namespace PrepOrder.Views
{
	public partial class SignalementWindow : Window
	{
		public string TypeProbleme =>
			((ComboBoxItem)cboType.SelectedItem).Content.ToString() ?? "Autre";

		public string? Commentaire =>
			string.IsNullOrWhiteSpace(txtCommentaire.Text) ? null : txtCommentaire.Text.Trim();

		public SignalementWindow(string article)
		{
			InitializeComponent();
			txtArticle.Text = article;
		}

		private void btnEnvoyer_Click(object sender, RoutedEventArgs e)
		{
			// Pour « Autre », on exige une explication
			if (TypeProbleme == "Autre" && Commentaire == null)
			{
				MessageBox.Show("Précise le problème dans le commentaire.",
					"Signalement incomplet",
					MessageBoxButton.OK,
					MessageBoxImage.Warning);
				return;
			}

			DialogResult = true;
		}
	}
}