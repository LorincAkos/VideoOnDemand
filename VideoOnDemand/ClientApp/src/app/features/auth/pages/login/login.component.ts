import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  mode: 'login' | 'register' = 'login';
  isSubmitting = false;
  showPassword = false;
  errorMessage = '';

  readonly form = this.fb.group({
    displayName: [''],
    email: ['', [
      Validators.required,
      Validators.email,
      Validators.maxLength(254),
    ]],
    password: ['', [
      Validators.required,
      Validators.maxLength(128),
    ]],
    confirmPassword: [''],
  });

  get isRegister(): boolean {
    return this.mode === 'register';
  }

  get passwordMismatch(): boolean {
    return this.isRegister &&
      this.form.controls.password.value !==
      this.form.controls.confirmPassword.value;
  }

  setMode(mode: 'login' | 'register'): void {
    if (this.isSubmitting || this.mode === mode) return;

    this.mode = mode;
    this.errorMessage = '';

    this.form.controls.password.setValidators([
      Validators.required,
      Validators.maxLength(128),
      ...(this.isRegister ? [Validators.minLength(8)] : []),
    ]);

    this.form.controls.confirmPassword.setValidators(
      this.isRegister ? [Validators.required] : [],
    );

    this.form.controls.displayName.setValidators(
      this.isRegister ? [Validators.required, Validators.maxLength(100),] : [],
    );

    this.form.controls.password.updateValueAndValidity();
    this.form.controls.confirmPassword.reset('');
    this.form.controls.confirmPassword.updateValueAndValidity();

    this.form.markAsUntouched();
  }

  submit(): void {
    console.log(this.isSubmitting)
    if (this.isSubmitting) return;

    this.form.markAllAsTouched();
    this.errorMessage = '';

    console.log(this.form.invalid || this.passwordMismatch)
    if (this.form.invalid || this.passwordMismatch) return;

    const values = this.form.getRawValue();

    const credentials = {
      email: values.email.trim(),
      displayName: values.displayName.trim(),
      password: values.password,
    };

    const request = this.isRegister
      ? this.authService.register(credentials)
      : this.authService.login(credentials);

    this.isSubmitting = true;

    request.pipe(
      finalize(() => this.isSubmitting = false),
    ).subscribe({
      next: () => {
        this.router.navigateByUrl(this.getReturnUrl(), {
          replaceUrl: true,
        });
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 401) {
          this.errorMessage = 'Incorrect email or password.';
        } else if (error.status === 409) {
          this.errorMessage = 'This email is already registered.';
        } else if (error.status === 429) {
          this.errorMessage = 'Too many attempts. Please try again later.';
        } else if (error.status === 0) {
          this.errorMessage = 'The server could not be reached.';
        } else {
          this.errorMessage = 'The request failed. Please try again.';
        }
      },
    });
  }

  private getReturnUrl(): string {
    const url = this.route.snapshot.queryParamMap.get('returnUrl');

    if (
      !url ||
      !url.startsWith('/') ||
      url.startsWith('//') ||
      url.includes('\\') ||
      /^\/login(?:[/?#;]|$)/i.test(url)
    ) {
      return '/home';
    }

    return url;
  }
}
