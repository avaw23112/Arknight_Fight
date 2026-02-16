using UnityEngine;

namespace Core.Graph.UIItem.ItemList
{
    public class UIItem
    {
        private GameObject m_item;
        public GameObject Item
        {
            get { return m_item; }
        }
        
        public UIItem(GameObject item)
        {
            m_item = item;
        }
        public virtual void Refresh()
        {
            
        }
    }
}