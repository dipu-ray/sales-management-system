
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.BLL.Exceptions;
using SalesManagement.BLL.Services;
using SalesManagement.Model.DTOs;
using SalesManagement.Model.Entities;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SalesController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        // GET: api/Sales
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var sales = await _saleService.GetAllWithDetailsAsync();

            return Ok(sales);
        }

        // GET: api/Sales/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });

            var sale = await _saleService.GetDetailsByIdAsync(id);

            if (sale == null)
                return NotFound(new
                {
                    message = "Sale not found."
                });

            return Ok(sale);
        }

        // POST: api/Sales
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create(CreateSaleRequest request)
        {
            if (request.Items == null || !request.Items.Any())
            {
                return BadRequest(new
                {
                    message = "At least one product is required."
                });
            }

            if (request.Discount < 0)
            {
                return BadRequest(new
                {
                    message = "Discount cannot be negative."
                });
            }

            if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
            {
                return BadRequest(new
                {
                    message = "Invoice number is required."
                });
            }

            if (request.CustomerId <= 0)
            {
                return BadRequest(new
                {
                    message = "Please select a valid customer."
                });
            }

            var sale = new Sale
            {
                InvoiceNumber = request.InvoiceNumber,
                CustomerId = request.CustomerId,
                SaleDate = request.SaleDate,
                Discount = request.Discount,
                Notes = request.Notes
            };

            // SaleService uses actual database SellingPrice.
            // Client-submitted UnitPrice is not trusted.
            var saleDetails = request.Items.Select(item =>
                new SaleDetails
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = 0,
                    TotalPrice = 0
                }).ToList();

            try
            {
                await _saleService.AddWithDetailsAsync(sale, saleDetails);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = sale.Id },
                    new
                    {
                        message = "Sale created successfully.",
                        saleId = sale.Id,
                        invoiceNumber = sale.InvoiceNumber,
                        totalAmount = sale.TotalAmount,
                        discount = sale.Discount,
                        netAmount = sale.NetAmount
                    }
                );
            }
            catch (DuplicateInvoiceException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Sale could not be saved because of a database constraint conflict."
                });
            }
        }

        // POST: api/Sales/5/payment
        [HttpPost("{id}/payment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddPayment(
            int id,
            CreateSalePaymentRequestDto request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });
            }

            var existingSale = await _saleService.GetByIdAsync(id);

            if (existingSale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            try
            {
                var paymentAdded = await _saleService.AddPaymentAsync(id, request);

                if (!paymentAdded)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                var updatedSale = await _saleService.GetDetailsByIdAsync(id);

                if (updatedSale == null)
                {
                    return NotFound(new
                    {
                        message = "Sale not found."
                    });
                }

                return Ok(new
                {
                    message = "Sale payment recorded successfully.",
                    sale = updatedSale
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Payment could not be saved because of a database conflict."
                });
            }
        }

        // DELETE: api/Sales/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });

            var existingSale = await _saleService.GetByIdAsync(id);

            if (existingSale == null)
            {
                return NotFound(new
                {
                    message = "Sale not found."
                });
            }

            try
            {
                await _saleService.DeleteAsync(id);

                return Ok(new
                {
                    message = "Sale deleted and stock restored successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    message = "Cannot delete this sale because related records exist."
                });
            }
        }
    }
}
