namespace CircusOfDeath.Core
{
    /// <summary>
    /// The cylinder. Load while open, close + spin to pick a start chamber,
    /// then each pull fires the current chamber and moves to the next.
    /// </summary>
    public class Revolver
    {
        private bool[] _chambers;

        public int Current { get; private set; }
        public bool IsClosed { get; private set; }
        public bool IsSpun { get; private set; }

        public Revolver(int chambers)
        {
            _chambers = new bool[chambers];
        }

        public int ChamberCount { get { return _chambers.Length; } }

        public bool HasBullet(int index) { return _chambers[index]; }

        public int LoadedCount
        {
            get
            {
                int n = 0;
                foreach (bool b in _chambers) if (b) n++;
                return n;
            }
        }

        public int EmptyCount { get { return ChamberCount - LoadedCount; } }

        /// <summary>Probability that the next pull is safe, as the HUD shows it.</summary>
        public float SurvivalChance
        {
            get { return ChamberCount == 0 ? 1f : (float)EmptyCount / ChamberCount; }
        }

        public bool NextHasBullet { get { return _chambers[Current]; } }

        /// <summary>Change chamber count (gun swap). Clears the cylinder.</summary>
        public void Resize(int chambers)
        {
            _chambers = new bool[chambers];
            Open();
        }

        public bool Toggle(int index)
        {
            if (IsClosed || index < 0 || index >= _chambers.Length) return false;
            _chambers[index] = !_chambers[index];
            return true;
        }

        public void SetLoaded(int index, bool loaded)
        {
            _chambers[index] = loaded;
        }

        public void Clear()
        {
            for (int i = 0; i < _chambers.Length; i++) _chambers[i] = false;
        }

        public void Open()
        {
            IsClosed = false;
            IsSpun = false;
            Current = 0;
        }

        public void CloseAndSpin(Rng rng)
        {
            IsClosed = true;
            Spin(rng);
        }

        public void Spin(Rng rng)
        {
            Current = rng.Range(0, _chambers.Length);
            IsSpun = true;
        }

        /// <summary>Fires the current chamber. A fired bullet is used up.</summary>
        public bool Fire()
        {
            bool bullet = _chambers[Current];
            _chambers[Current] = false;
            Current = (Current + 1) % _chambers.Length;
            return bullet;
        }
    }
}
