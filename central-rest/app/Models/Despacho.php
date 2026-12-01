<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Despacho extends Model
{
    use HasFactory;

    protected $table = 'despacho';
    protected $fillable = [ 'la placa', 'estacion', 'combustible','litros', 'fecha', 'hora',];

    protected function casts(): array
    {
        return ['fecha' => 'date:Y-m-d', 'placa' => 'decimal:2', 'estacion' => 'integer','combustible' => 'integer','litros' => 'decimal:2'];
    }

    public function vehiculo(): HasMany
    {
        return $this->hasMany(Vehiculo::class, 'saldo_d');
    }
}
