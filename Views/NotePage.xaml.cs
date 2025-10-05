using NoteApp.Models;
using NoteApp.ViewModels;

namespace NoteApp.Views;

public partial class NotePage : ContentPage
{
    private readonly NoteViewModel _viewModel;

    public NotePage(NoteViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        NotesCollection.ItemsSource = _viewModel.Notes;
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            DisplayAlert("Error", "Please enter a title", "OK");
            return;
        }

        if (_viewModel.SelectedNote != null)
        {
            // Update existing note
            var updatedNote = new Note
            {
                Id = _viewModel.SelectedNote.Id,
                Title = TitleEntry.Text,
                Content = ContentEditor.Text ?? string.Empty,
                CreatedAt = _viewModel.SelectedNote.CreatedAt
            };
            _viewModel.UpdateNote(updatedNote);
        }
        else
        {
            // Create new note
            var newNote = new Note
            {
                Title = TitleEntry.Text,
                Content = ContentEditor.Text ?? string.Empty
            };
            _viewModel.AddNote(newNote);
        }

        ClearInputs();
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var noteId = button?.CommandParameter as string;
        
        if (noteId != null)
        {
            _viewModel.DeleteNote(noteId);
        }
    }

    private void OnNoteSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Note selectedNote)
        {
            _viewModel.SelectedNote = selectedNote;
            TitleEntry.Text = selectedNote.Title;
            ContentEditor.Text = selectedNote.Content;
        }
    }

    private void ClearInputs()
    {
        _viewModel.SelectedNote = null;
        TitleEntry.Text = string.Empty;
        ContentEditor.Text = string.Empty;
    }
}