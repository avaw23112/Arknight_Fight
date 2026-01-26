using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InjectPipeline
{
	/// <summary>
	/// 深拷贝：返回一个与当前对象内容相同，但引用完全独立的新对象
	/// </summary>
	public interface ICloneable<out T>
	{
		/// <returns>
		/// 返回深拷贝后的新实例（T 类型）。
		/// </returns>
		T Clone();
	}
}