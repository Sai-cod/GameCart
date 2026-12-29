
    import { CommonModule } from '@angular/common';
    import { HttpErrorResponse } from '@angular/common/http';
    import { ChangeDetectorRef, Component, inject, OnInit } from '@angular/core';
    import { FormsModule } from '@angular/forms';

    import { Game } from '../../models/game';
    import {
    SystemRequirement,
    SystemRequirementLevel,
    CreateSystemRequirementRequest,
    UpdateSystemRequirementRequest
    } from '../../models/system-requirement';
    import { OperatingSystem } from '../../models/operating-system';

    import { GameService } from '../../services/game';
    import { OperatingSystemService } from '../../services/operating-system';
    import { SystemRequirementService } from '../../services/system-requirement';

    @Component({
    selector: 'app-system-requirements',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './system-requirements.html',
    styleUrl: './system-requirements.css'
    })
    export class SystemRequirements implements OnInit {

    private readonly gameService = inject(GameService);
    private readonly operatingSystemService = inject(OperatingSystemService);
    private readonly systemRequirementService = inject(SystemRequirementService);
    private readonly cdr = inject(ChangeDetectorRef);

    readonly RequirementLevel = SystemRequirementLevel;

    systemRequirements: SystemRequirement[] = [];
    games: Game[] = [];
    operatingSystems: OperatingSystem[] = [];

    isLoading = false;
    isSaving = false;
    isModalOpen = false;
    isEditing = false;

    editingId: number | null = null;

    searchTerm = '';

    successMessage = '';
    errorMessage = '';

    formData: CreateSystemRequirementRequest = this.createEmptyForm();

    ngOnInit(): void {
        this.loadGames();
        this.loadOperatingSystems();
        this.loadSystemRequirements();
    }

    private createEmptyForm(): CreateSystemRequirementRequest {
        return {
        gameId: 0,
        operatingSystemId: 0,
        level: SystemRequirementLevel.Minimum,
        processor: '',
        memoryGB: 1,
        graphics: '',
        storageGB: 1
        };
    }

    loadGames(): void {
        this.gameService.getGames(1, 100).subscribe({
        next: (response) => {
            this.games = [...response.data].sort(
            (a, b) => a.id - b.id
            );

            this.cdr.markForCheck();
        },
        error: () => {
            this.errorMessage = 'Failed to load games.';
            this.cdr.markForCheck();
        }
        });
    }

    loadOperatingSystems(): void {
        this.operatingSystemService.getOperatingSystems(1, 100).subscribe({
        next: (response) => {
            this.operatingSystems = [...response.data].sort(
            (a, b) => a.id - b.id
            );

            this.cdr.markForCheck();
        },
        error: () => {
            this.errorMessage = 'Failed to load operating systems.';
            this.cdr.markForCheck();
        }
        });
    }

    loadSystemRequirements(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.systemRequirementService.getSystemRequirements(
        1,
        100,
        this.searchTerm
        ).subscribe({
        next: (response) => {
            this.systemRequirements = [...response.data].sort(
            (a, b) => a.id - b.id
            );

            this.isLoading = false;
            this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
            this.errorMessage = this.getErrorMessage(
            error,
            'Failed to load system requirements.'
            );

            this.isLoading = false;
            this.cdr.markForCheck();
        }
        });
    }

    search(): void {
        this.loadSystemRequirements();
    }

    openAddModal(): void {
        this.isEditing = false;
        this.editingId = null;
        this.formData = this.createEmptyForm();

        this.successMessage = '';
        this.errorMessage = '';
        this.isModalOpen = true;
    }

    openEditModal(requirement: SystemRequirement): void {
        this.isEditing = true;
        this.editingId = requirement.id;

        this.formData = {
        gameId: requirement.gameId,
        operatingSystemId: requirement.operatingSystemId,
        level: requirement.level,
        processor: requirement.processor,
        memoryGB: requirement.memoryGB,
        graphics: requirement.graphics,
        storageGB: requirement.storageGB
        };

        this.successMessage = '';
        this.errorMessage = '';
        this.isModalOpen = true;
    }

    closeModal(): void {
        if (this.isSaving) {
        return;
        }

        this.isModalOpen = false;
        this.editingId = null;
        this.formData = this.createEmptyForm();
    }

    saveSystemRequirement(): void {
        this.successMessage = '';
        this.errorMessage = '';

        if (
        !this.formData.gameId && !this.isEditing ||
        !this.formData.operatingSystemId ||
        !this.formData.processor.trim() ||
        !this.formData.graphics.trim() ||
        this.formData.memoryGB < 1 ||
        this.formData.memoryGB > 1024 ||
        this.formData.storageGB < 1 ||
        this.formData.storageGB > 10000
        ) {
        this.errorMessage = 'Please enter all required fields with valid values.';
        return;
        }

        if (this.isEditing && this.editingId !== null) {
        const updateRequest: UpdateSystemRequirementRequest = {
            operatingSystemId: this.formData.operatingSystemId,
            level: this.formData.level,
            processor: this.formData.processor.trim(),
            memoryGB: this.formData.memoryGB,
            graphics: this.formData.graphics.trim(),
            storageGB: this.formData.storageGB
        };

        this.isSaving = true;

        this.systemRequirementService.updateSystemRequirement(
            this.editingId,
            updateRequest
        ).subscribe({
            next: () => {
            this.isSaving = false;
            this.isModalOpen = false;
            this.successMessage = 'System requirement updated successfully.';
            this.loadSystemRequirements();
            this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
            this.isSaving = false;
            this.errorMessage = this.getErrorMessage(
                error,
                'Failed to update system requirement.'
            );
            this.cdr.markForCheck();
            }
        });

        return;
        }

        const createRequest: CreateSystemRequirementRequest = {
        ...this.formData,
        processor: this.formData.processor.trim(),
        graphics: this.formData.graphics.trim()
        };

        this.isSaving = true;

        this.systemRequirementService.createSystemRequirement(
        createRequest
        ).subscribe({
        next: () => {
            this.isSaving = false;
            this.isModalOpen = false;
            this.successMessage = 'System requirement created successfully.';
            this.loadSystemRequirements();
            this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
            this.isSaving = false;
            this.errorMessage = this.getErrorMessage(
            error,
            'Failed to create system requirement.'
            );
            this.cdr.markForCheck();
        }
        });
    }

    deleteSystemRequirement(requirement: SystemRequirement): void {
        const confirmed = confirm(
        `Are you sure you want to delete the system requirement for this game?`
        );

        if (!confirmed) {
        return;
        }

        this.successMessage = '';
        this.errorMessage = '';

        this.systemRequirementService.deleteSystemRequirement(
        requirement.id
        ).subscribe({
        next: () => {
            this.successMessage = 'System requirement deleted successfully.';
            this.loadSystemRequirements();
            this.cdr.markForCheck();
        },
        error: (error: HttpErrorResponse) => {
            this.errorMessage = this.getErrorMessage(
            error,
            'Failed to delete system requirement.'
            );
            this.cdr.markForCheck();
        }
        });
    }

    getGameName(gameId: number): string {
        return this.games.find(game => game.id === gameId)?.name
        ?? `Game #${gameId}`;
    }

    getOperatingSystemName(operatingSystemId: number): string {
        return this.operatingSystems.find(
        os => os.id === operatingSystemId
        )?.name ?? `Operating System #${operatingSystemId}`;
    }

    getLevelName(level: SystemRequirementLevel): string {
        return level === SystemRequirementLevel.Recommended
        ? 'Recommended'
        : 'Minimum';
    }

    private getErrorMessage(
        error: HttpErrorResponse,
        fallback: string
    ): string {
        return error.error?.detail
        || error.error?.message
        || error.error?.title
        || fallback;
    }
    }
