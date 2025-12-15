import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AssetStore } from './asset-store';

describe('AssetStore', () => {
  let component: AssetStore;
  let fixture: ComponentFixture<AssetStore>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AssetStore]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AssetStore);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
