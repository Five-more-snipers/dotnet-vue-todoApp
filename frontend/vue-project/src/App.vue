<script setup>
import { ref, onMounted } from 'vue'

const todos = ref([])
const newTaskTitle = ref('') // Variabel baru untuk menyimpan teks dari input form

// 1. Fungsi GET (Mengambil data)
const fetchTodos = async () => {
  try {
    const response = await fetch('https://localhost:PORT_FILL/api/todoitems')
    if (response.ok) {
      todos.value = await response.json()
    }
  } catch (error) {
    console.error('Terjadi kesalahan koneksi:', error)
  }
}

// 3. Fungsi DELETE (Hapus data)
const deleteTask = async (id) => {
  try {
    const response = await fetch(`https://localhost:PORT_FILL/api/todoitems/${id}`, {
      method: 'DELETE'
    })

    if (response.ok) {
      fetchTodos() 
    }
  } catch (error) {
    console.error('Gagal menghapus tugas:', error)
  }
}

// 2. Fungsi POST (Menambah data baru)
const addTask = async () => {
  // Cegah pengiriman jika input kosong
  if (newTaskTitle.value.trim() === '') return

  const newTask = {
    title: newTaskTitle.value,
    isCompleted: false
  }

  try {
    const response = await fetch('https://localhost:PORT_FILL/api/todoitems', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json' // Beritahu .NET bahwa kita mengirim JSON
      },
      body: JSON.stringify(newTask)
    })

    if (response.ok) {
      newTaskTitle.value = '' // Kosongkan kolom input setelah sukses
      fetchTodos() // Panggil ulang fungsi GET agar list di layar langsung ter-update
    }
  } catch (error) {
    console.error('Gagal menambah tugas:', error)
  }
}

onMounted(() => {
  fetchTodos()
})
</script>

<template>
  <main class="container">
    <h1>To-Do List API (.NET + Vue)</h1>

    <form @submit.prevent="addTask" class="add-form">
      <input 
        v-model="newTaskTitle" 
        type="text" 
        placeholder="Mau ngerjain apa hari ini?" 
        class="task-input"
      />
      <button type="submit" class="btn-add">Tambah</button>
    </form>

    <p v-if="todos.length === 0">Belum ada tugas. Yuk, tambahkan tugas pertamamu!</p>

    <ul v-else>
      <li v-for="item in todos" :key="item.id">
        <input type="checkbox" :checked="item.isCompleted" disabled />
        <span>{{ item.title }}</span>
        
        <button @click="deleteTask(item.id)" class="btn-delete">Hapus</button>
      </li>
    </ul>
  </main>
</template>

<style>
/* Tambahan styling agar form terlihat rapi */
.container { font-family: sans-serif; padding: 20px; max-width: 600px; margin: auto; }
.add-form { display: flex; gap: 10px; margin-bottom: 20px; }
.task-input { flex: 1; padding: 8px; font-size: 16px; }
.btn-add { padding: 8px 16px; font-size: 16px; cursor: pointer; background-color: #4CAF50; color: white; border: none; }
.completed { text-decoration: line-through; color: gray; }
li { margin-bottom: 10px; list-style-type: none; display: flex; align-items: center; gap: 10px; }
.btn-delete {
  margin-left: auto; /* Mendorong tombol ke kanan */
  padding: 4px 8px;
  background-color: #ff4d4d;
  color: white;
  border: none;
  cursor: pointer;
}
</style>