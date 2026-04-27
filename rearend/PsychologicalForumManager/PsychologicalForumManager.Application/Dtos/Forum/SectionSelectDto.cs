using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PsychologicalForumManager.Application.Dtos.Forum
{
    /// <summary>
    /// 板块选择DTO（用于级联选择）
    /// </summary>
    public class SectionSelectDto
    {
        /// <summary>
        /// 板块ID
        /// </summary>
        public Guid Value { get; set; }

        /// <summary>
        /// 板块名称
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// 子板块
        /// </summary>
        public List<SectionSelectDto> Children { get; set; }
    }
}
