using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using myshop.Entities.Models;
using myshop.Entities.ViewModels;
using myshop.Models;
using myShop.BLL.Services.Interfaces;
using myShop.BLL.DTOS;
using myShop.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.BLL.Services.AttachmentServiec;
using myShop.BLL.Specifications.ProductSpecifications;
using myShop.BLL.QueryParams;

namespace myShop.BLL.Services.Classes
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IMapper _mapper;
        private readonly IAttachmentServiec _attachmentServiec;

        public ProductService(IUnitOfWork unitOfWork , 
               IWebHostEnvironment webHostEnvironment , IMapper mapper ,
               IAttachmentServiec attachmentServiec) 
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _mapper = mapper;
            _attachmentServiec = attachmentServiec;
        }
        public async Task<bool> CreateAsync(ProductVM productVM)
        {
            string? newImage = null;

            try
            {
                if (productVM.ImageFile is not null)
                {
                    newImage = await _attachmentServiec.UploadAsync(
                        productVM.ImageFile.OpenReadStream(),
                        productVM.ImageFile.FileName,
                        "Products");

                    if (string.IsNullOrWhiteSpace(newImage))
                        return false;

                    productVM.Product.Img = newImage;
                }
                else
                {
                    productVM.Product.Img = "Placeholder.webp";
                }


                await _unitOfWork
                    .GetGenericRepository<Product, int>()
                    .AddAsync(productVM.Product);

                var isCreated =
                    await _unitOfWork.SaveChangesAsync() > 0;

                if (!isCreated)
                {
                    DeleteNewImage(newImage);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                DeleteNewImage(newImage);

                return false;
            }
        }

        private void DeleteNewImage(string? newImage)
        {
            if (!string.IsNullOrWhiteSpace(newImage))
            {
                var imageName = Path.GetFileName(newImage);

                _attachmentServiec.Delete(
                    imageName,
                    "Products");
            }
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _unitOfWork.GetGenericRepository<Product, int>().GetByIdAsync(id);
            if (product is null)
                return false;

            product.IsDeleted = true;
            product.DeletedAt = DateTime.UtcNow;

            return  await _unitOfWork.SaveChangesAsync() > 0;

        } // done

        public async Task<PaginatedList<ProductListDTO>> GetPagedAsync(ProductQueryParams queryParams)
        {
            var spec = new ProductSPecification(queryParams);

            var products = await _unitOfWork.ProductRepository
                .GetAllWithSpecification(spec);

            var totalCount = await _unitOfWork
                .GetGenericRepository<Product, int>()
                .CountAsync();

            var productsDTO = _mapper.Map<List<ProductListDTO>>(products);

            return new PaginatedList<ProductListDTO>(
                productsDTO,
                totalCount,
                queryParams.PageIndex,
                queryParams.PageSize
            );


        } // done

        public async Task<IEnumerable<SelectListItem>> GetCategoriesAsync()
        {
            var Categories = await _unitOfWork.GetGenericRepository<Category , int>().GetAllAsync();

            return Categories.Select(x => new SelectListItem {
                      Text = x.Name, 
                      Value = x.Id.ToString() 
            });


        } // done

        public async Task<bool> UpdateAsync(ProductVM productVM)
        {
            var repo = _unitOfWork.GetGenericRepository<Product, int>();

            var product = await repo.GetByIdAsync(productVM.Product.Id);

            if (product is null)
                return false;


            var oldImg = product.Img;


            _mapper.Map(productVM.Product, product);

            string? newImagePath = null;


            if (productVM.ImageFile is not null)
            {
                newImagePath = await _attachmentServiec.UploadAsync(
                    productVM.ImageFile.OpenReadStream(),
                    productVM.ImageFile.FileName,
                    "Products"
                );

                if (string.IsNullOrWhiteSpace(newImagePath))
                    return false;


                product.Img = newImagePath;
            }

            repo.Update(product);

            var result = await _unitOfWork.SaveChangesAsync() > 0;

            if (result)
            {
                if (productVM.ImageFile is not null &&
                    !string.IsNullOrWhiteSpace(oldImg))
                {
                    var oldImageName = Path.GetFileName(oldImg);

                    if (!oldImageName.Equals("Placeholder.webp",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        _attachmentServiec.Delete(
                            oldImageName,
                            "uploads/Products"
                        );
                    }
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(newImagePath))
                {
                    var newImageName = Path.GetFileName(newImagePath);

                    _attachmentServiec.Delete(
                        newImageName,
                        "uploads/Products"
                    );
                }
            }

            return result;
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            var product = await _unitOfWork.GetGenericRepository<Product , int>().GetByIdAsync(id);
            // check if product is null
            if (product is null)
                return null;
            //  map from product to productVM
            return product; 
                
        } // done

        public async Task<IEnumerable<ProductListDTO>> GetAllAsync()
        {
            var products =   _unitOfWork.ProductRepository.GetAllWithLoadedData();
            return _mapper.Map<IEnumerable<ProductListDTO>>(products);

        }

        public async Task<IEnumerable<ProductListDTO>> GetArchivedProducts()
        {
            var archivedProducts = await _unitOfWork.ProductRepository.GetAllWithLoadedData()
                                   .IgnoreQueryFilters().Where(p => p.IsDeleted).ToListAsync();
            return _mapper.Map<IEnumerable<ProductListDTO>>(archivedProducts);
        }

        public async Task<bool> RestoreArchivedProductAsync(int id)
        {
            var product = await _unitOfWork.ProductRepository.GetAllWithLoadedData()
                         .IgnoreQueryFilters().Where(p => p.Id == id)
                         .FirstOrDefaultAsync();
            if (product is null) return false;

            product.IsDeleted = false;
            product.DeletedAt = null;

            return await _unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
