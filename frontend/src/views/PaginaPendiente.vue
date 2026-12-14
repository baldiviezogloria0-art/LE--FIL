<script setup>
defineProps({
  titulo: { type: String, required: true },
  descripcion: { type: String, required: true },
})
</script>

<template>
  <section>
    <h1>{{ titulo }}</h1>
    <p>{{ descripcion }}</p>
  </section>
</template>
