import React, { useState } from 'react';
import { View, FlatList, TextInput, Button, Text, StyleSheet, SafeAreaView } from 'react-native';
import { useTasks } from './hooks/useTasks';

export default function App() {
  const { tasks, addTask, toggleTask, deleteTask } = useTasks();
  const [text, setText] = useState('');

  const handleAddTask = () => {
    if (text.trim().length > 0) { // Só adiciona se tiver texto
      addTask(text);
      setText('');
    }
  };

  return (
    <SafeAreaView style={styles.container}>
      <TextInput 
        style={styles.input}
        value={text} 
        onChangeText={setText} 
        placeholder="Nova tarefa..." 
      />
      <Button title="Adicionar" onPress={handleAddTask} />
      
      <FlatList 
        data={tasks}
        keyExtractor={item => item.id}
        renderItem={({ item }) => (
          <View style={styles.taskItem}>
            <Text onPress={() => toggleTask(item.id)} style={styles.taskText}>
              {item.completed ? '✅ ' : '⬜ '} {item.text}
            </Text>
            <Button title="Excluir" color="#ff5c5c" onPress={() => deleteTask(item.id)} />
          </View>
        )}
      />
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, padding: 20, marginTop: 40 },
  input: { borderWidth: 1, borderColor: '#ccc', padding: 10, marginBottom: 10, borderRadius: 5 },
  taskItem: { 
    flexDirection: 'row', 
    justifyContent: 'space-between', 
    alignItems: 'center',
    paddingVertical: 10,
    borderBottomWidth: 1,
    borderBottomColor: '#eee'
  },
  taskText: { fontSize: 16, flex: 1 }
});