using System.Collections.Generic;
using UnityEngine;

namespace Core.Graph.UIItem.ItemList
{
    public class ItemList
    {
        private GameObject m_listRoot;
        
        List<UIItem> m_items;

        public ItemList(GameObject listRoot)
        {
            m_listRoot = listRoot;
            m_items = new List<UIItem>();
        }
        
        public void Add(UIItem item)
        {
            item.Item.transform.SetParent(m_listRoot.transform, false);
            m_items.Add(item);
        }
        
        public void Remove(UIItem item)
        {
            item.Item.transform.SetParent(null, false);
            m_items.Remove(item);
        }

        public void Refresh()
        {
            foreach (var item in m_items)
            {
                item.Item.transform.SetParent(m_listRoot.transform, false);
                item.Refresh();
            }
        }
    }
}