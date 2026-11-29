import { inject } from '@angular/core';
import { map, shareReplay } from 'rxjs';
import { ApiService } from '../core/api.service';

export function firstBuilding() {
  return inject(ApiService).dashboard().pipe(map(d => d.buildings[0]), shareReplay(1));
}
