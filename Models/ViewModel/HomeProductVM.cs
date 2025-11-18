using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LapTrinh.Models.ViewModel
{
    public class HomeProductVM
    {
        // tiêu chí search theo tên, mô tả sp, loại sp 
        public string SearchTerm { get; set; }

        // thuộc tính hỗ trợ phân trang 
        public int PageNumber { get; set; } // trang hiện tại 
        public int PageSize { get; set; } // số sản phẩm mỗi trang 

        // DANH SÁCH SẢN PHẨM NỔI BẬT 
        public List<Product> FeaturedProducts { get; set; }

        // DANH SÁCH SẢN PHẨM MƯỚI ĐÃ PHÂN TRANG 
        public PagedList.IPagedList<Product> NewProducts { get; set; }
    }
}