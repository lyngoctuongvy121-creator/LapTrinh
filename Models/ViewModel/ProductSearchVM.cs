using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList.Mvc;

namespace LapTrinh.Models.ViewModel
{
    public class ProductSearchVM
    {
        // tiêu chí search theo tên, mô tả hoặc loại sản phẩm
        public string SearchTerm { get; set; }

        // tiêu chí search theo giá
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        // thứ tự sắp xếp 
        public string SortOrder { get; set; }

        // thuộc tính hỗ trợ phân trang 
        public int PageNumber { get; set; } // trang hiện tại
        public int PageSize { get; set; } = 10; // số sản phẩm mỗi trang 

        // danh sách sản phẩm đã phân trang 
        public PagedList.IPagedList<Product> Products { get; set; }

        // danh sách sản phẩm thỏa điều kiện tìm kiếm 
        //public List<Product> Products { get; set; }
    }
}