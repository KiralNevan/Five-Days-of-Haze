using System.Collections.Generic;

namespace FiveDaysOfHaze.Documents
{
    public sealed class DocumentQueue
    {
        private readonly List<DocumentDefinition> _documents = new List<DocumentDefinition>();
        private int _index;

        public int Count => _documents.Count - _index;

        public int TotalCount => _documents.Count;

        public int ProcessedCount => _index;

        public bool IsEmpty => _index >= _documents.Count;

        public void Load(IEnumerable<DocumentDefinition> documents)
        {
            _documents.Clear();
            _index = 0;

            if (documents == null)
            {
                return;
            }

            foreach (var document in documents)
            {
                if (document != null)
                {
                    _documents.Add(document);
                }
            }
        }

        public bool TryPeek(out DocumentDefinition document)
        {
            if (IsEmpty)
            {
                document = null;
                return false;
            }

            document = _documents[_index];
            return true;
        }

        public bool TryPeek(int offset, out DocumentDefinition document)
        {
            var index = _index + offset;
            if (offset < 0 || index < 0 || index >= _documents.Count)
            {
                document = null;
                return false;
            }

            document = _documents[index];
            return true;
        }

        public void Advance()
        {
            if (!IsEmpty)
            {
                _index++;
            }
        }
    }
}
