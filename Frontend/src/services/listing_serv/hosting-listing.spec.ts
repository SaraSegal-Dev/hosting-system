import { TestBed } from '@angular/core/testing';

import { HostingListingService } from './hosting-listing';

describe('HostingListing', () => {
  let service: HostingListingService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(HostingListingService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
