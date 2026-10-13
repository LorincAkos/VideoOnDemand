import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class EnumConverterService {

  constructor() { }

  getText<T extends number>(
    value: T,
    map: Partial<Record<T, string>>,
    fallback = null
  ): string | null {
    return map[value] ?? fallback;
  }
}
