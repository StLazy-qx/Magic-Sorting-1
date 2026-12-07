using System.Collections.Generic;
using Assets.Source.Scripts.InteractiveObjects;
using Random = UnityEngine.Random;

namespace Assets.Source.Scripts.Factory
{
    public class RandomColumnSelector
    {
        private readonly List<MagicColumn> _buffer = new();

        public bool TryPick(IReadOnlyList<MagicColumn> columns, out MagicColumn column)
        {
            column = null;

            if (columns == null)
                return false;

            _buffer.Clear();

            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].CanAddCell())
                    _buffer.Add(columns[i]);
            }

            if (_buffer.Count == 0)
                return false;

            column = _buffer[Random.Range(0, _buffer.Count)];

            return true;
        }
    }
}