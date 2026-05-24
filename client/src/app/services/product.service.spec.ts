import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ProductService]
    });
    service = TestBed.inject(ProductService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('should fetch products with search query param', () => {
    service.getProducts({ search: 'laptop', page: 1, pageSize: 10 }).subscribe();

    const req = httpMock.expectOne(
      (r) => r.url === '/api/products' && r.params.get('search') === 'laptop'
    );
    expect(req.request.method).toBe('GET');
    req.flush({ items: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 0 });
  });

  it('should delete a product by id', () => {
    const id = '22222222-2222-2222-2222-222222222201';
    service.deleteProduct(id).subscribe();

    const req = httpMock.expectOne(`/api/products/${id}`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});
