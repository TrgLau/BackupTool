class ListViewItemComparer : System.Collections.IComparer
{
    private int col;
    private bool ascending;

    public ListViewItemComparer(int column, bool ascending)
    {
        col = column;
        this.ascending = ascending;
    }

    public int Compare(object x, object y)
    {
        var itemX = ((ListViewItem)x).SubItems[col].Text;
        var itemY = ((ListViewItem)y).SubItems[col].Text;

        if (col == 1 && DateTime.TryParse(itemX, out var dx) && DateTime.TryParse(itemY, out var dy))
        {
            return ascending ? dx.CompareTo(dy) : dy.CompareTo(dx);
        }

        if (col == 2)
        {
            if (long.TryParse(itemX.Replace(" Ko", "").Trim(), out var sx) &&
                long.TryParse(itemY.Replace(" Ko", "").Trim(), out var sy))
            {
                return ascending ? sx.CompareTo(sy) : sy.CompareTo(sx);
            }
        }
        return ascending ? string.Compare(itemX, itemY) : string.Compare(itemY, itemX);
    }
}