import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ZonesManagementComponent } from './zones-management.component';

describe('ZonesManagementComponent', () => {
  let component: ZonesManagementComponent;
  let fixture: ComponentFixture<ZonesManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ZonesManagementComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ZonesManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
