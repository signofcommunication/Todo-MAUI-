using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using NoteApp.Models;

namespace NoteApp.ViewModels
{
    public class NoteViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Note> _notes;
        private Note _selectedNote;

        public NoteViewModel()
        {
            Notes = new ObservableCollection<Note>();
        }

        public ObservableCollection<Note> Notes
        {
            get => _notes;
            set
            {
                _notes = value;
                OnPropertyChanged();
            }
        }

        public Note SelectedNote
        {
            get => _selectedNote;
            set
            {
                _selectedNote = value;
                OnPropertyChanged();
            }
        }

        public void AddNote(Note note)
        {
            Notes.Add(note);
        }

        public void UpdateNote(Note note)
        {
            var existingNote = Notes.FirstOrDefault(n => n.Id == note.Id);
            if (existingNote != null)
            {
                var index = Notes.IndexOf(existingNote);
                note.UpdatedAt = DateTime.Now;
                Notes[index] = note;
            }
        }

        public void DeleteNote(string noteId)
        {
            var note = Notes.FirstOrDefault(n => n.Id == noteId);
            if (note != null)
            {
                Notes.Remove(note);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
