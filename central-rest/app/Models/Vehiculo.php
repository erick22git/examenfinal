<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class Vehiculo extends Model
{
    use HasFactory;

    protected $table = 'vehiculo';
    protected $fillable = ['estado','cupo_d', 'litros_hoy', 'saldo_d','despachos'];

    protected function casts(): array
    {
        return ['saldo_d' => 'integer', 'numero_asiento' => 'integer'];
    }

    public function saldo_d(): BelongsTo
    {
        return $this->belongsTo(Saldo::class, 'saldo_d');
    }
}
